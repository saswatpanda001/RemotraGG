using Microsoft.Extensions.Options;
using Remotra.Application.Common;
using Remotra.Application.DTOs;
using Remotra.Application.Settings;
using Remotra.Core.Entities;
using Remotra.Core.Enums;
using Remotra.Core.Interfaces;
using Remotra.Core.ValueObjects;

namespace Remotra.Application.Services.Implementations;

public class WithdrawalService : IWithdrawalService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly BusinessSettings _settings;
    private const decimal MinWithdrawalAmountIdr = 50000m;
    private const decimal MinWithdrawalAmountUsdt = 5m;

    public WithdrawalService(IUnitOfWork unitOfWork, IOptions<BusinessSettings> settings)
    {
        _unitOfWork = unitOfWork;
        _settings = settings.Value;
    }

    public async Task<ServiceResult<WithdrawalDto>> RequestAsync(Guid userId, RequestWithdrawalRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return ServiceResult<WithdrawalDto>.Fail("User not found");
        }

        if (!user.IsSeller)
        {
            return ServiceResult<WithdrawalDto>.Fail("Only sellers can request withdrawals");
        }

        var minAmount = request.Currency == Currency.IDR ? MinWithdrawalAmountIdr : MinWithdrawalAmountUsdt;
        if (request.Amount < minAmount)
        {
            return ServiceResult<WithdrawalDto>.Fail($"Minimum withdrawal amount is {minAmount} {request.Currency}");
        }

        if (request.Amount > user.AvailableBalance)
        {
            return ServiceResult<WithdrawalDto>.Fail("Insufficient balance");
        }

        Withdrawal withdrawal;
        var money = Money.Create(request.Amount, request.Currency);
        var hasKyc = user.KycStatus == KycStatus.Approved;

        if (request.Method == WithdrawalMethod.BankTransfer)
        {
            if (!hasKyc)
            {
                return ServiceResult<WithdrawalDto>.Fail("KYC verification is required for bank transfers");
            }

            if (user.BankAccount == null)
            {
                return ServiceResult<WithdrawalDto>.Fail("Please add a bank account first");
            }

            withdrawal = Withdrawal.CreateBankWithdrawal(
                userId, money, user.BankAccount, hasKyc,
                _settings.WithdrawalFeePercentage,
                _settings.NonKycWithdrawalDelayDays);
        }
        else if (request.Method == WithdrawalMethod.CryptoUSDT)
        {
            if (user.CryptoWallet == null)
            {
                return ServiceResult<WithdrawalDto>.Fail("Please add a crypto wallet first");
            }

            withdrawal = Withdrawal.CreateCryptoWithdrawal(
                userId, money, user.CryptoWallet, hasKyc,
                _settings.WithdrawalFeePercentage,
                _settings.NonKycWithdrawalDelayDays);
        }
        else
        {
            return ServiceResult<WithdrawalDto>.Fail("Unsupported withdrawal method");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            user.DeductFromAvailableBalance(request.Amount);

            await _unitOfWork.Withdrawals.AddAsync(withdrawal, cancellationToken);
            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ServiceResult<WithdrawalDto>.Ok(MapToDto(withdrawal, user));
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<ServiceResult<IReadOnlyList<WithdrawalSummaryDto>>> GetUserWithdrawalsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var withdrawals = await _unitOfWork.Withdrawals.GetByUserAsync(userId, cancellationToken);

        var result = withdrawals.Select(w => new WithdrawalSummaryDto
        {
            Id = w.Id,
            Status = w.Status.ToString(),
            Amount = w.Amount.Amount,
            NetAmount = w.NetAmount.Amount,
            Currency = w.Amount.Currency.ToString(),
            Method = w.Method.ToString(),
            CreatedAt = w.CreatedAt,
            ProcessedAt = w.ProcessedAt
        }).ToList();

        return ServiceResult<IReadOnlyList<WithdrawalSummaryDto>>.Ok(result);
    }

    public async Task<ServiceResult<WithdrawalDto>> GetByIdAsync(Guid userId, Guid withdrawalId, CancellationToken cancellationToken = default)
    {
        var withdrawal = await _unitOfWork.Withdrawals.GetByIdAsync(withdrawalId, cancellationToken);
        if (withdrawal == null)
        {
            return ServiceResult<WithdrawalDto>.Fail("Withdrawal not found");
        }

        if (withdrawal.UserId != userId)
        {
            return ServiceResult<WithdrawalDto>.Fail("You don't have access to this withdrawal");
        }

        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        return ServiceResult<WithdrawalDto>.Ok(MapToDto(withdrawal, user!));
    }

    public async Task<ServiceResult> CancelAsync(Guid userId, Guid withdrawalId, CancellationToken cancellationToken = default)
    {
        var withdrawal = await _unitOfWork.Withdrawals.GetByIdAsync(withdrawalId, cancellationToken);
        if (withdrawal == null)
        {
            return ServiceResult.Fail("Withdrawal not found");
        }

        if (withdrawal.UserId != userId)
        {
            return ServiceResult.Fail("You don't have access to this withdrawal");
        }

        if (withdrawal.Status != WithdrawalStatus.Pending)
        {
            return ServiceResult.Fail("Only pending withdrawals can be cancelled");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            withdrawal.Cancel();

            var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
            user!.AddToAvailableBalance(withdrawal.Amount.Amount);

            _unitOfWork.Withdrawals.Update(withdrawal);
            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ServiceResult.Ok();
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<ServiceResult<WithdrawalBalanceDto>> GetBalanceInfoAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return ServiceResult<WithdrawalBalanceDto>.Fail("User not found");
        }

        var delayHours = user.KycStatus == KycStatus.Approved ? 0 : _settings.NonKycWithdrawalDelayDays * 24;

        return ServiceResult<WithdrawalBalanceDto>.Ok(new WithdrawalBalanceDto
        {
            AvailableBalance = user.AvailableBalance,
            PendingBalance = user.PendingBalance,
            MinWithdrawalAmount = MinWithdrawalAmountIdr,
            WithdrawalFeePercentage = _settings.WithdrawalFeePercentage,
            DelayHours = delayHours,
            HasBankAccount = user.BankAccount != null,
            HasCryptoWallet = user.CryptoWallet != null,
            IsKycVerified = user.KycStatus == KycStatus.Approved
        });
    }

    public async Task<ServiceResult> SaveBankAccountAsync(Guid userId, SaveBankAccountRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return ServiceResult.Fail("User not found");
        }

        if (user.KycStatus != KycStatus.Approved)
        {
            return ServiceResult.Fail("KYC verification is required to add a bank account");
        }

        var bankAccount = BankAccount.Create(
            request.BankCode,
            request.BankName,
            request.AccountNumber,
            request.AccountHolderName);

        user.SetBankAccount(bankAccount);
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> SaveCryptoWalletAsync(Guid userId, SaveCryptoWalletRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return ServiceResult.Fail("User not found");
        }

        if (!CryptoWallet.IsValidTRC20Address(request.WalletAddress))
        {
            return ServiceResult.Fail("Invalid TRC20 wallet address format");
        }

        var cryptoWallet = CryptoWallet.CreateTRC20(request.WalletAddress);
        user.SetCryptoWallet(cryptoWallet);
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult.Ok();
    }

    public async Task ProcessPendingWithdrawalsAsync(CancellationToken cancellationToken = default)
    {
        var withdrawals = await _unitOfWork.Withdrawals.GetPendingWithdrawalsReadyForProcessingAsync(cancellationToken);

        foreach (var withdrawal in withdrawals)
        {
            if (withdrawal.IsReadyForProcessing())
            {
                withdrawal.MarkAsProcessing();
                _unitOfWork.Withdrawals.Update(withdrawal);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static WithdrawalDto MapToDto(Withdrawal withdrawal, User user)
    {
        return new WithdrawalDto
        {
            Id = withdrawal.Id,
            Status = withdrawal.Status.ToString(),
            Amount = withdrawal.Amount.Amount,
            Fee = withdrawal.Fee.Amount,
            NetAmount = withdrawal.NetAmount.Amount,
            Currency = withdrawal.Amount.Currency.ToString(),
            Method = withdrawal.Method.ToString(),
            TransactionId = withdrawal.TransactionReference,
            FailureReason = withdrawal.FailureReason,
            ProcessedAt = withdrawal.ProcessedAt,
            ScheduledAt = withdrawal.ScheduledReleaseAt,
            CreatedAt = withdrawal.CreatedAt,
            BankAccount = user.BankAccount != null ? new BankAccountDto
            {
                BankCode = user.BankAccount.BankCode,
                BankName = user.BankAccount.BankName,
                AccountNumber = MaskAccountNumber(user.BankAccount.AccountNumber),
                AccountHolderName = user.BankAccount.AccountHolderName
            } : null,
            CryptoWallet = user.CryptoWallet != null ? new CryptoWalletDto
            {
                WalletAddress = MaskWalletAddress(user.CryptoWallet.Address),
                Network = user.CryptoWallet.Network
            } : null
        };
    }

    private static string MaskAccountNumber(string accountNumber)
    {
        if (accountNumber.Length <= 4)
            return accountNumber;

        return new string('*', accountNumber.Length - 4) + accountNumber[^4..];
    }

    private static string MaskWalletAddress(string address)
    {
        if (address.Length <= 10)
            return address;

        return address[..6] + "..." + address[^4..];
    }
}

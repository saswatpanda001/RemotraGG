using Remotra.Core.Common;
using Remotra.Core.Enums;
using Remotra.Core.ValueObjects;

namespace Remotra.Core.Entities;

public class Withdrawal : BaseEntity
{
    public Money Amount { get; private set; } = null!;
    public Money Fee { get; private set; } = null!;
    public Money NetAmount { get; private set; } = null!;
    public WithdrawalMethod Method { get; private set; }
    public WithdrawalStatus Status { get; private set; } = WithdrawalStatus.Pending;
    public string? TransactionReference { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTime ScheduledReleaseAt { get; private set; }
    public DateTime? ProcessedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    // Destination
    public string? BankName { get; private set; }
    public string? BankAccountNumber { get; private set; }
    public string? BankAccountHolderName { get; private set; }
    public string? CryptoWalletAddress { get; private set; }
    public string? CryptoNetwork { get; private set; }

    // Relationships
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;

    private Withdrawal() { }

    public static Withdrawal CreateBankWithdrawal(
        Guid userId,
        Money amount,
        BankAccount bankAccount,
        bool hasKyc,
        int feePercentage = 6,
        int nonKycDelayDays = 2)
    {
        if (!hasKyc)
            throw new InvalidOperationException("KYC verification required for bank withdrawals");

        return CreateWithdrawal(
            userId,
            amount,
            WithdrawalMethod.BankTransfer,
            hasKyc,
            feePercentage,
            nonKycDelayDays,
            bankAccount: bankAccount);
    }

    public static Withdrawal CreateCryptoWithdrawal(
        Guid userId,
        Money amount,
        CryptoWallet wallet,
        bool hasKyc,
        int feePercentage = 6,
        int nonKycDelayDays = 2)
    {
        return CreateWithdrawal(
            userId,
            amount,
            WithdrawalMethod.CryptoUSDT,
            hasKyc,
            feePercentage,
            nonKycDelayDays,
            cryptoWallet: wallet);
    }

    private static Withdrawal CreateWithdrawal(
        Guid userId,
        Money amount,
        WithdrawalMethod method,
        bool hasKyc,
        int feePercentage,
        int nonKycDelayDays,
        BankAccount? bankAccount = null,
        CryptoWallet? cryptoWallet = null)
    {
        var fee = amount.CalculatePercentage(feePercentage);
        var netAmount = amount.Subtract(fee);
        var delay = hasKyc ? TimeSpan.Zero : TimeSpan.FromDays(nonKycDelayDays);

        var withdrawal = new Withdrawal
        {
            UserId = userId,
            Amount = amount,
            Fee = fee,
            NetAmount = netAmount,
            Method = method,
            ScheduledReleaseAt = DateTime.UtcNow.Add(delay)
        };

        if (bankAccount != null)
        {
            withdrawal.BankName = bankAccount.BankName;
            withdrawal.BankAccountNumber = bankAccount.AccountNumber;
            withdrawal.BankAccountHolderName = bankAccount.AccountHolderName;
        }

        if (cryptoWallet != null)
        {
            withdrawal.CryptoWalletAddress = cryptoWallet.Address;
            withdrawal.CryptoNetwork = cryptoWallet.Network;
        }

        return withdrawal;
    }

    public void MarkAsProcessing()
    {
        if (Status != WithdrawalStatus.Pending)
            throw new InvalidOperationException("Withdrawal is not pending");

        if (DateTime.UtcNow < ScheduledReleaseAt)
            throw new InvalidOperationException("Withdrawal is not yet eligible for processing");

        Status = WithdrawalStatus.Processing;
        ProcessedAt = DateTime.UtcNow;
        SetUpdated();
    }

    public void Complete(string transactionReference)
    {
        if (Status != WithdrawalStatus.Processing)
            throw new InvalidOperationException("Withdrawal is not processing");

        Status = WithdrawalStatus.Completed;
        TransactionReference = transactionReference;
        CompletedAt = DateTime.UtcNow;
        SetUpdated();
    }

    public void Fail(string reason)
    {
        if (Status != WithdrawalStatus.Processing && Status != WithdrawalStatus.Pending)
            throw new InvalidOperationException("Cannot fail this withdrawal");

        Status = WithdrawalStatus.Failed;
        FailureReason = reason;
        SetUpdated();
    }

    public void Cancel()
    {
        if (Status != WithdrawalStatus.Pending)
            throw new InvalidOperationException("Can only cancel pending withdrawals");

        Status = WithdrawalStatus.Cancelled;
        SetUpdated();
    }

    public bool IsReadyForProcessing() =>
        Status == WithdrawalStatus.Pending &&
        DateTime.UtcNow >= ScheduledReleaseAt;

    public TimeSpan GetTimeUntilRelease()
    {
        var remaining = ScheduledReleaseAt - DateTime.UtcNow;
        return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
    }

    public string GetMaskedDestination()
    {
        return Method switch
        {
            WithdrawalMethod.BankTransfer => $"{BankName} - ****{BankAccountNumber?[^4..]}",
            WithdrawalMethod.CryptoUSDT => $"{CryptoNetwork}: {CryptoWalletAddress?[..6]}...{CryptoWalletAddress?[^4..]}",
            _ => "Unknown"
        };
    }
}

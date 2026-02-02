using Remotra.Core.Enums;
using Remotra.Core.ValueObjects;

namespace Remotra.Application.DTOs;

public record WithdrawalDto
{
    public Guid Id { get; init; }
    public string Status { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public decimal Fee { get; init; }
    public decimal NetAmount { get; init; }
    public string Currency { get; init; } = "IDR";
    public string Method { get; init; } = string.Empty;
    public string? TransactionId { get; init; }
    public string? FailureReason { get; init; }
    public DateTime? ProcessedAt { get; init; }
    public DateTime? ScheduledAt { get; init; }
    public DateTime CreatedAt { get; init; }

    public BankAccountDto? BankAccount { get; init; }
    public CryptoWalletDto? CryptoWallet { get; init; }
}

public record WithdrawalSummaryDto
{
    public Guid Id { get; init; }
    public string Status { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public decimal NetAmount { get; init; }
    public string Currency { get; init; } = "IDR";
    public string Method { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? ProcessedAt { get; init; }
}

public record BankAccountDto
{
    public string BankCode { get; init; } = string.Empty;
    public string BankName { get; init; } = string.Empty;
    public string AccountNumber { get; init; } = string.Empty;
    public string AccountHolderName { get; init; } = string.Empty;
}

public record CryptoWalletDto
{
    public string WalletAddress { get; init; } = string.Empty;
    public string Network { get; init; } = "TRC20";
}

public record RequestWithdrawalRequest
{
    public decimal Amount { get; init; }
    public Currency Currency { get; init; }
    public WithdrawalMethod Method { get; init; }
}

public record SaveBankAccountRequest
{
    public string BankCode { get; init; } = string.Empty;
    public string BankName { get; init; } = string.Empty;
    public string AccountNumber { get; init; } = string.Empty;
    public string AccountHolderName { get; init; } = string.Empty;
}

public record SaveCryptoWalletRequest
{
    public string WalletAddress { get; init; } = string.Empty;
    public string Network { get; init; } = "TRC20";
}

public record WithdrawalBalanceDto
{
    public decimal AvailableBalance { get; init; }
    public decimal PendingBalance { get; init; }
    public decimal MinWithdrawalAmount { get; init; }
    public decimal WithdrawalFeePercentage { get; init; }
    public int DelayHours { get; init; }
    public bool HasBankAccount { get; init; }
    public bool HasCryptoWallet { get; init; }
    public bool IsKycVerified { get; init; }
}

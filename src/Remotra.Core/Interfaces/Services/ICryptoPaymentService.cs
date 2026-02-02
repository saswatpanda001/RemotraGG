using Remotra.Core.Entities;

namespace Remotra.Core.Interfaces.Services;

public interface ICryptoPaymentService
{
    Task<CryptoPaymentResult> CreatePaymentAsync(decimal amountUsd, string orderId, CancellationToken cancellationToken = default);
    Task<CryptoPaymentStatus> GetPaymentStatusAsync(string paymentId, CancellationToken cancellationToken = default);
    Task<decimal> GetCurrentUsdtRateAsync(string currency, CancellationToken cancellationToken = default);
    Task<bool> VerifyTransactionAsync(string walletAddress, decimal expectedAmount, string transactionHash, CancellationToken cancellationToken = default);
}

public class CryptoPaymentResult
{
    public bool Success { get; set; }
    public string? PaymentId { get; set; }
    public string? WalletAddress { get; set; }
    public decimal Amount { get; set; }
    public string Network { get; set; } = "TRC20";
    public DateTime ExpiresAt { get; set; }
    public string? ErrorMessage { get; set; }
}

public class CryptoPaymentStatus
{
    public bool IsPaid { get; set; }
    public bool IsExpired { get; set; }
    public bool IsPending { get; set; }
    public decimal? PaidAmount { get; set; }
    public string? TransactionHash { get; set; }
    public DateTime? PaidAt { get; set; }
}

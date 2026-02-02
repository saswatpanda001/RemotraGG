using Remotra.Core.Entities;
using Remotra.Core.Enums;
using Remotra.Core.ValueObjects;

namespace Remotra.Core.Interfaces.Services;

public interface IPaymentService
{
    Task<PaymentResult> CreateQrisPaymentAsync(Order order, CancellationToken cancellationToken = default);
    Task<PaymentResult> CreateBankTransferPaymentAsync(Order order, string bankCode, CancellationToken cancellationToken = default);
    Task<PaymentResult> CreateCryptoPaymentAsync(Order order, CancellationToken cancellationToken = default);
    Task<bool> VerifyPaymentAsync(string externalPaymentId, CancellationToken cancellationToken = default);
    Task<PaymentStatus> GetPaymentStatusAsync(string externalPaymentId, CancellationToken cancellationToken = default);
    Task<bool> RefundPaymentAsync(Payment payment, CancellationToken cancellationToken = default);
}

public class PaymentResult
{
    public bool Success { get; set; }
    public string? ExternalPaymentId { get; set; }
    public string? PaymentUrl { get; set; }
    public string? QrCodeUrl { get; set; }
    public string? VirtualAccountNumber { get; set; }
    public string? BankCode { get; set; }
    public string? CryptoWalletAddress { get; set; }
    public decimal? CryptoAmount { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime ExpiresAt { get; set; }
}

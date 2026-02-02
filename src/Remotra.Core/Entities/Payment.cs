using Remotra.Core.Common;
using Remotra.Core.Enums;
using Remotra.Core.ValueObjects;

namespace Remotra.Core.Entities;

public class Payment : BaseEntity
{
    public string PaymentNumber { get; private set; } = string.Empty;
    public Money Amount { get; private set; } = null!;
    public PaymentMethod Method { get; private set; }
    public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;
    public string? ExternalPaymentId { get; private set; }
    public string? ExternalPaymentUrl { get; private set; }
    public string? QrCodeUrl { get; private set; }
    public string? VirtualAccountNumber { get; private set; }
    public string? BankCode { get; private set; }
    public string? CryptoWalletAddress { get; private set; }
    public decimal? CryptoAmount { get; private set; }
    public string? CryptoNetwork { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? PaidAt { get; private set; }
    public string? FailureReason { get; private set; }

    // Webhook data
    public string? WebhookPayload { get; private set; }
    public DateTime? WebhookReceivedAt { get; private set; }

    // Relationships
    public Guid OrderId { get; private set; }
    public Order Order { get; private set; } = null!;

    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;

    private Payment() { }

    public static Payment Create(
        Order order,
        PaymentMethod method,
        TimeSpan? expiration = null)
    {
        var expirationTime = expiration ?? TimeSpan.FromMinutes(30);

        return new Payment
        {
            PaymentNumber = GeneratePaymentNumber(),
            Amount = order.Amount,
            Method = method,
            OrderId = order.Id,
            UserId = order.BuyerId,
            ExpiresAt = DateTime.UtcNow.Add(expirationTime)
        };
    }

    private static string GeneratePaymentNumber()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var random = new Random().Next(10000, 99999);
        return $"PAY-{timestamp}-{random}";
    }

    public void SetQrisPayment(string externalPaymentId, string qrCodeUrl)
    {
        if (Method != PaymentMethod.Qris)
            throw new InvalidOperationException("This is not a QRIS payment");

        ExternalPaymentId = externalPaymentId;
        QrCodeUrl = qrCodeUrl;
        SetUpdated();
    }

    public void SetBankTransferPayment(string externalPaymentId, string virtualAccountNumber, string bankCode)
    {
        if (Method != PaymentMethod.BankTransfer)
            throw new InvalidOperationException("This is not a bank transfer payment");

        ExternalPaymentId = externalPaymentId;
        VirtualAccountNumber = virtualAccountNumber;
        BankCode = bankCode;
        SetUpdated();
    }

    public void SetCryptoPayment(string walletAddress, decimal cryptoAmount, string network)
    {
        if (Method != PaymentMethod.CryptoUSDT)
            throw new InvalidOperationException("This is not a crypto payment");

        CryptoWalletAddress = walletAddress;
        CryptoAmount = cryptoAmount;
        CryptoNetwork = network;
        SetUpdated();
    }

    public void SetExternalPaymentUrl(string url)
    {
        ExternalPaymentUrl = url;
        SetUpdated();
    }

    public void MarkAsPaid(string? webhookPayload = null)
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException("Payment is not pending");

        if (IsExpired())
            throw new InvalidOperationException("Payment has expired");

        Status = PaymentStatus.Completed;
        PaidAt = DateTime.UtcNow;
        WebhookPayload = webhookPayload;
        WebhookReceivedAt = DateTime.UtcNow;
        SetUpdated();
    }

    public void MarkAsFailed(string reason, string? webhookPayload = null)
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException("Payment is not pending");

        Status = PaymentStatus.Failed;
        FailureReason = reason;
        WebhookPayload = webhookPayload;
        WebhookReceivedAt = DateTime.UtcNow;
        SetUpdated();
    }

    public void MarkAsExpired()
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException("Payment is not pending");

        Status = PaymentStatus.Expired;
        SetUpdated();
    }

    public void Refund()
    {
        if (Status != PaymentStatus.Completed)
            throw new InvalidOperationException("Can only refund completed payments");

        Status = PaymentStatus.Refunded;
        SetUpdated();
    }

    public bool IsExpired() => DateTime.UtcNow > ExpiresAt && Status == PaymentStatus.Pending;

    public bool IsPending() => Status == PaymentStatus.Pending && !IsExpired();

    public bool IsCompleted() => Status == PaymentStatus.Completed;

    public TimeSpan GetTimeUntilExpiration()
    {
        var remaining = ExpiresAt - DateTime.UtcNow;
        return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
    }
}

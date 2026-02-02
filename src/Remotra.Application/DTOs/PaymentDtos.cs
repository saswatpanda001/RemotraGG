using Remotra.Core.Enums;

namespace Remotra.Application.DTOs;

public record PaymentDto
{
    public Guid Id { get; init; }
    public Guid OrderId { get; init; }
    public string Status { get; init; } = string.Empty;
    public string Method { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "IDR";
    public string? TransactionId { get; init; }
    public string? PaymentUrl { get; init; }
    public string? QrCodeUrl { get; init; }
    public DateTime? ExpiresAt { get; init; }
    public DateTime? PaidAt { get; init; }
    public DateTime CreatedAt { get; init; }
}

public record CreatePaymentRequest
{
    public Guid OrderId { get; init; }
    public PaymentMethod Method { get; init; }
}

public record PaymentWebhookRequest
{
    public string TransactionId { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public decimal? Amount { get; init; }
    public string? Currency { get; init; }
    public DateTime? PaidAt { get; init; }
    public Dictionary<string, string>? Metadata { get; init; }
}

public record XenditWebhookRequest
{
    public string Id { get; init; } = string.Empty;
    public string ExternalId { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string? PaymentMethod { get; init; }
    public string? PaymentChannel { get; init; }
    public DateTime? PaidAt { get; init; }
}

public record CryptoPaymentWebhookRequest
{
    public string TransactionHash { get; init; } = string.Empty;
    public string FromAddress { get; init; } = string.Empty;
    public string ToAddress { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string TokenSymbol { get; init; } = "USDT";
    public int Confirmations { get; init; }
    public DateTime Timestamp { get; init; }
}

public record PaymentStatusResponse
{
    public string Status { get; init; } = string.Empty;
    public string? PaymentUrl { get; init; }
    public string? QrCodeUrl { get; init; }
    public DateTime? ExpiresAt { get; init; }
    public bool IsPaid { get; init; }
}

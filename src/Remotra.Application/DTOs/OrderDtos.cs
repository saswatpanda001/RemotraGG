using Remotra.Core.Enums;

namespace Remotra.Application.DTOs;

public record OrderDto
{
    public Guid Id { get; init; }
    public string OrderNumber { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal Amount { get; init; }
    public decimal TransactionFee { get; init; }
    public decimal SellerEarnings { get; init; }
    public string Currency { get; init; } = "IDR";
    public string PaymentMethod { get; init; } = string.Empty;
    public string PaymentStatus { get; init; } = string.Empty;
    public string? PaymentReference { get; init; }
    public string? DeliveryData { get; init; }
    public bool DeliveryDataViewed { get; init; }
    public string? BuyerNotes { get; init; }
    public DateTime? PaidAt { get; init; }
    public DateTime? DeliveredAt { get; init; }
    public DateTime? CompletedAt { get; init; }
    public DateTime AutoConfirmAt { get; init; }
    public bool IsAutoConfirmed { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }

    public OrderBuyerDto Buyer { get; init; } = null!;
    public OrderSellerDto Seller { get; init; } = null!;
    public OrderListingDto Listing { get; init; } = null!;
    public OrderEscrowDto? Escrow { get; init; }
}

public record OrderSummaryDto
{
    public Guid Id { get; init; }
    public string OrderNumber { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "IDR";
    public int Quantity { get; init; }
    public string ListingTitle { get; init; } = string.Empty;
    public string? ListingThumbnail { get; init; }
    public string SellerUsername { get; init; } = string.Empty;
    public string BuyerUsername { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime AutoConfirmAt { get; init; }
}

public record OrderBuyerDto
{
    public Guid Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string? AvatarUrl { get; init; }
}

public record OrderSellerDto
{
    public Guid Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string? AvatarUrl { get; init; }
    public decimal Rating { get; init; }
}

public record OrderListingDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? ThumbnailUrl { get; init; }
    public string GameName { get; init; } = string.Empty;
}

public record OrderEscrowDto
{
    public Guid Id { get; init; }
    public string Status { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public DateTime? HeldAt { get; init; }
    public DateTime? ReleasedAt { get; init; }
}

public record CreateOrderRequest
{
    public Guid ListingId { get; init; }
    public int Quantity { get; init; } = 1;
    public string? BuyerNotes { get; init; }
    public PaymentMethod PaymentMethod { get; init; }
}

public record DeliverOrderRequest
{
    public string? DeliveryData { get; init; }
}

public record OrderListRequest
{
    public OrderStatus? Status { get; init; }
    public DateTime? FromDate { get; init; }
    public DateTime? ToDate { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}

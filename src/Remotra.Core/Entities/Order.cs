using Remotra.Core.Common;
using Remotra.Core.Enums;
using Remotra.Core.ValueObjects;

namespace Remotra.Core.Entities;

public class Order : BaseEntity
{
    public string OrderNumber { get; private set; } = string.Empty;
    public Money Amount { get; private set; } = null!;
    public Money TransactionFee { get; private set; } = null!;
    public Money SellerEarnings { get; private set; } = null!;
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public PaymentMethod PaymentMethod { get; private set; }
    public PaymentStatus PaymentStatus { get; private set; } = PaymentStatus.Pending;
    public string? PaymentReference { get; private set; }
    public DateTime? PaidAt { get; private set; }
    public DateTime? DeliveredAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }
    public string? CancellationReason { get; private set; }
    public DateTime AutoConfirmAt { get; private set; }
    public bool IsAutoConfirmed { get; private set; }
    public int Quantity { get; private set; } = 1;

    // Delivery data (for auto-delivery, decrypted and sent after payment)
    public string? DeliveryData { get; private set; }
    public bool DeliveryDataViewed { get; private set; }

    // Buyer notes/instructions
    public string? BuyerNotes { get; private set; }

    // Relationships
    public Guid ListingId { get; private set; }
    public Listing Listing { get; private set; } = null!;

    public Guid BuyerId { get; private set; }
    public User Buyer { get; private set; } = null!;

    public Guid SellerId { get; private set; }
    public User Seller { get; private set; } = null!;

    // Escrow
    public Guid? EscrowId { get; private set; }
    public Escrow? Escrow { get; private set; }

    // Dispute
    public Guid? DisputeId { get; private set; }
    public Dispute? Dispute { get; private set; }

    // Review
    public Guid? ReviewId { get; private set; }
    public Review? Review { get; private set; }

    // Messages
    private readonly List<Message> _messages = [];
    public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();

    private Order() { }

    public static Order Create(
        Listing listing,
        Guid buyerId,
        PaymentMethod paymentMethod,
        int feePercentage,
        int autoConfirmHours,
        int quantity = 1,
        string? buyerNotes = null)
    {
        if (listing.SellerId == buyerId)
            throw new InvalidOperationException("Cannot buy your own listing");
        if (!listing.IsAvailable())
            throw new InvalidOperationException("Listing is not available");
        if (quantity > listing.Stock)
            throw new InvalidOperationException("Requested quantity exceeds available stock");
        if (quantity < 1)
            throw new ArgumentException("Quantity must be at least 1", nameof(quantity));
        if (feePercentage < 0 || feePercentage > 100)
            throw new ArgumentException("Fee percentage must be between 0 and 100", nameof(feePercentage));

        var totalAmount = listing.Price.Multiply(quantity);
        var transactionFee = totalAmount.CalculatePercentage(feePercentage);
        var sellerEarnings = totalAmount.Subtract(transactionFee);

        return new Order
        {
            OrderNumber = GenerateOrderNumber(),
            Amount = totalAmount,
            TransactionFee = transactionFee,
            SellerEarnings = sellerEarnings,
            PaymentMethod = paymentMethod,
            ListingId = listing.Id,
            BuyerId = buyerId,
            SellerId = listing.SellerId,
            Quantity = quantity,
            BuyerNotes = buyerNotes,
            AutoConfirmAt = DateTime.UtcNow.AddHours(autoConfirmHours)
        };
    }

    private static string GenerateOrderNumber()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var random = new Random().Next(1000, 9999);
        return $"RMT-{timestamp}-{random}";
    }

    public void MarkAsPaid(string paymentReference, int autoConfirmHours = 48)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Order is not in pending status");

        PaymentStatus = PaymentStatus.Completed;
        PaymentReference = paymentReference;
        PaidAt = DateTime.UtcNow;
        Status = OrderStatus.Paid;
        AutoConfirmAt = DateTime.UtcNow.AddHours(autoConfirmHours);
        SetUpdated();
    }

    public void MarkAsProcessing()
    {
        if (Status != OrderStatus.Paid)
            throw new InvalidOperationException("Order must be paid before processing");

        Status = OrderStatus.Processing;
        SetUpdated();
    }

    public void Deliver(string? deliveryData = null)
    {
        if (Status != OrderStatus.Paid && Status != OrderStatus.Processing)
            throw new InvalidOperationException("Order must be paid or processing to deliver");

        DeliveryData = deliveryData;
        DeliveredAt = DateTime.UtcNow;
        Status = OrderStatus.Delivered;
        SetUpdated();
    }

    public void MarkDeliveryViewed()
    {
        DeliveryDataViewed = true;
        SetUpdated();
    }

    public void Complete(bool isAutoConfirm = false)
    {
        if (Status != OrderStatus.Delivered)
            throw new InvalidOperationException("Order must be delivered before completion");

        Status = OrderStatus.Completed;
        CompletedAt = DateTime.UtcNow;
        IsAutoConfirmed = isAutoConfirm;
        SetUpdated();
    }

    public void Cancel(string reason)
    {
        if (Status == OrderStatus.Completed || Status == OrderStatus.Refunded)
            throw new InvalidOperationException("Cannot cancel completed or refunded orders");

        Status = OrderStatus.Cancelled;
        CancelledAt = DateTime.UtcNow;
        CancellationReason = reason;
        SetUpdated();
    }

    public void OpenDispute()
    {
        if (Status != OrderStatus.Delivered && Status != OrderStatus.Paid && Status != OrderStatus.Processing)
            throw new InvalidOperationException("Cannot open dispute for this order status");

        Status = OrderStatus.Disputed;
        SetUpdated();
    }

    public void Refund()
    {
        Status = OrderStatus.Refunded;
        PaymentStatus = PaymentStatus.Refunded;
        SetUpdated();
    }

    public void SetEscrow(Escrow escrow)
    {
        EscrowId = escrow.Id;
        Escrow = escrow;
        SetUpdated();
    }

    public void SetDispute(Dispute dispute)
    {
        DisputeId = dispute.Id;
        Dispute = dispute;
        SetUpdated();
    }

    public void SetReview(Review review)
    {
        ReviewId = review.Id;
        Review = review;
        SetUpdated();
    }

    public bool CanBeConfirmed() => Status == OrderStatus.Delivered;

    public bool CanBeDisputed()
    {
        if (Status == OrderStatus.Completed && CompletedAt.HasValue)
        {
            return DateTime.UtcNow - CompletedAt.Value <= TimeSpan.FromDays(7);
        }
        return Status == OrderStatus.Delivered || Status == OrderStatus.Paid || Status == OrderStatus.Processing;
    }

    public bool CanBeCancelled() =>
        Status == OrderStatus.Pending ||
        Status == OrderStatus.Paid ||
        Status == OrderStatus.Processing;

    public bool CanBeReviewed() =>
        Status == OrderStatus.Completed &&
        ReviewId == null;

    public bool ShouldAutoConfirm() =>
        Status == OrderStatus.Delivered &&
        DateTime.UtcNow >= AutoConfirmAt;

    public TimeSpan GetTimeUntilAutoConfirm()
    {
        if (Status != OrderStatus.Delivered)
            return TimeSpan.Zero;

        var remaining = AutoConfirmAt - DateTime.UtcNow;
        return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
    }
}

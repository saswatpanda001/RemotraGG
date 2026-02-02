using Remotra.Core.Common;

namespace Remotra.Core.Entities;

public class Review : BaseEntity
{
    public int Rating { get; private set; }
    public string? Comment { get; private set; }
    public bool IsAnonymous { get; private set; }

    // Review tags
    public bool FastDelivery { get; private set; }
    public bool AccurateDescription { get; private set; }
    public bool GoodCommunication { get; private set; }

    // Seller response
    public string? SellerResponse { get; private set; }
    public DateTime? SellerRespondedAt { get; private set; }

    // Relationships
    public Guid OrderId { get; private set; }
    public Order Order { get; private set; } = null!;

    public Guid ReviewerId { get; private set; }
    public User Reviewer { get; private set; } = null!;

    public Guid SellerId { get; private set; }
    public User Seller { get; private set; } = null!;

    public Guid ListingId { get; private set; }
    public Listing Listing { get; private set; } = null!;

    private Review() { }

    public static Review Create(
        Guid orderId,
        Guid reviewerId,
        Guid sellerId,
        Guid listingId,
        int rating,
        string? comment = null,
        bool isAnonymous = false)
    {
        if (rating < 1 || rating > 5)
            throw new ArgumentException("Rating must be between 1 and 5", nameof(rating));

        return new Review
        {
            OrderId = orderId,
            ReviewerId = reviewerId,
            SellerId = sellerId,
            ListingId = listingId,
            Rating = rating,
            Comment = comment,
            IsAnonymous = isAnonymous
        };
    }

    public void SetTags(bool fastDelivery, bool accurateDescription, bool goodCommunication)
    {
        FastDelivery = fastDelivery;
        AccurateDescription = accurateDescription;
        GoodCommunication = goodCommunication;
        SetUpdated();
    }

    public void AddSellerResponse(string response)
    {
        if (string.IsNullOrWhiteSpace(response))
            throw new ArgumentException("Response cannot be empty", nameof(response));

        if (SellerResponse != null)
            throw new InvalidOperationException("Seller has already responded to this review");

        SellerResponse = response;
        SellerRespondedAt = DateTime.UtcNow;
        SetUpdated();
    }

    public void UpdateComment(string? comment)
    {
        Comment = comment;
        SetUpdated();
    }

    public bool IsPositive() => Rating >= 4;
    public bool IsNegative() => Rating <= 2;
    public bool IsNeutral() => Rating == 3;
}

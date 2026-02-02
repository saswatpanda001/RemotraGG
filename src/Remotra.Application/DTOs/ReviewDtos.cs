namespace Remotra.Application.DTOs;

public record ReviewDto
{
    public Guid Id { get; init; }
    public int Rating { get; init; }
    public string? Comment { get; init; }
    public string? SellerResponse { get; init; }
    public DateTime? SellerRespondedAt { get; init; }
    public bool IsAnonymous { get; init; }
    public DateTime CreatedAt { get; init; }
    public ReviewerDto Reviewer { get; init; } = null!;
    public ReviewOrderDto Order { get; init; } = null!;
}

public record ReviewSummaryDto
{
    public Guid Id { get; init; }
    public int Rating { get; init; }
    public string? Comment { get; init; }
    public bool HasSellerResponse { get; init; }
    public string ReviewerName { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}

public record ReviewerDto
{
    public Guid Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string? AvatarUrl { get; init; }
}

public record ReviewOrderDto
{
    public Guid Id { get; init; }
    public string OrderNumber { get; init; } = string.Empty;
    public string ListingTitle { get; init; } = string.Empty;
}

public record CreateReviewRequest
{
    public Guid OrderId { get; init; }
    public int Rating { get; init; }
    public string? Comment { get; init; }
    public bool IsAnonymous { get; init; }
}

public record AddSellerResponseRequest
{
    public string Response { get; init; } = string.Empty;
}

public record SellerRatingDto
{
    public Guid SellerId { get; init; }
    public decimal AverageRating { get; init; }
    public int TotalReviews { get; init; }
    public int FiveStarCount { get; init; }
    public int FourStarCount { get; init; }
    public int ThreeStarCount { get; init; }
    public int TwoStarCount { get; init; }
    public int OneStarCount { get; init; }
}

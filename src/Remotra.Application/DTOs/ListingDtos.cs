using Remotra.Core.Enums;

namespace Remotra.Application.DTOs;

public record ListingDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string Currency { get; init; } = "IDR";
    public string Type { get; init; } = string.Empty;
    public int Stock { get; init; }
    public string DeliveryType { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public bool IsBoosted { get; init; }
    public DateTime? BoostedAt { get; init; }
    public int SoldCount { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }

    public SellerSummaryDto Seller { get; init; } = null!;
    public GameSummaryDto Game { get; init; } = null!;
    public CategorySummaryDto? Category { get; init; }
    public List<string> ImageUrls { get; init; } = new();
}

public record ListingSummaryDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string Currency { get; init; } = "IDR";
    public string Type { get; init; } = string.Empty;
    public int Stock { get; init; }
    public bool IsBoosted { get; init; }
    public int SoldCount { get; init; }
    public string? ThumbnailUrl { get; init; }
    public SellerSummaryDto Seller { get; init; } = null!;
    public string GameName { get; init; } = string.Empty;
    public string? CategoryName { get; init; }
}

public record SellerSummaryDto
{
    public Guid Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string? AvatarUrl { get; init; }
    public decimal Rating { get; init; }
    public int TotalSales { get; init; }
    public bool IsOnline { get; init; }
    public DateTime? LastSeenAt { get; init; }
}

public record GameSummaryDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? IconUrl { get; init; }
}

public record CategorySummaryDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
}

public record CreateListingRequest
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public Currency Currency { get; init; } = Currency.IDR;
    public ListingType Type { get; init; }
    public Guid GameId { get; init; }
    public Guid CategoryId { get; init; }
    public int Stock { get; init; } = 1;
    public DeliveryType DeliveryType { get; init; }
    public string? DeliveryInstructions { get; init; }
    public string? DeliveryDataEncrypted { get; init; }
    public List<string>? ImageUrls { get; init; }
}

public record UpdateListingRequest
{
    public string? Title { get; init; }
    public string? Description { get; init; }
    public decimal? Price { get; init; }
    public Currency? Currency { get; init; }
    public int? Stock { get; init; }
    public string? DeliveryInstructions { get; init; }
    public string? DeliveryDataEncrypted { get; init; }
    public List<string>? ImageUrls { get; init; }
    public bool? IsActive { get; init; }
}

public record ListingSearchRequest
{
    public string? SearchTerm { get; init; }
    public Guid? GameId { get; init; }
    public Guid? CategoryId { get; init; }
    public ListingType? Type { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public Currency? Currency { get; init; }
    public bool? OnlyBoosted { get; init; }
    public string SortBy { get; init; } = "recent";
    public bool Ascending { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}

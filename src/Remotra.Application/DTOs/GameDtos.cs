namespace Remotra.Application.DTOs;

public record GameDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? IconUrl { get; init; }
    public string? BannerUrl { get; init; }
    public bool IsActive { get; init; }
    public int ListingCount { get; init; }
    public DateTime CreatedAt { get; init; }
    public List<CategoryDto> Categories { get; init; } = new();
}

public record GameListItemDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? IconUrl { get; init; }
    public int ListingCount { get; init; }
    public string FirstLetter { get; init; } = string.Empty;
}

public record CategoryDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? Description { get; init; }
    public int ListingCount { get; init; }
    public Guid? ParentCategoryId { get; init; }
    public List<CategoryDto> SubCategories { get; init; } = new();
}

public record CreateGameRequest
{
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? IconUrl { get; init; }
    public string? BannerUrl { get; init; }
}

public record UpdateGameRequest
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public string? IconUrl { get; init; }
    public string? BannerUrl { get; init; }
    public bool? IsActive { get; init; }
}

public record CreateCategoryRequest
{
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public Guid GameId { get; init; }
    public Guid? ParentCategoryId { get; init; }
    public Core.Enums.ListingType ListingType { get; init; } = Core.Enums.ListingType.InGameItem;
}

public record GamesByLetterDto
{
    public string Letter { get; init; } = string.Empty;
    public List<GameListItemDto> Games { get; init; } = new();
}

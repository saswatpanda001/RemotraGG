using Remotra.Core.Common;
using Remotra.Core.Enums;

namespace Remotra.Core.Entities;

public class Category : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public ListingType ListingType { get; private set; }
    public bool IsActive { get; private set; } = true;
    public int SortOrder { get; private set; }

    // Parent category for nested categories
    public Guid? ParentCategoryId { get; private set; }
    public Category? ParentCategory { get; private set; }

    private readonly List<Category> _subCategories = [];
    public IReadOnlyCollection<Category> SubCategories => _subCategories.AsReadOnly();

    // Game relationship
    public Guid GameId { get; private set; }
    public Game Game { get; private set; } = null!;

    private readonly List<Listing> _listings = [];
    public IReadOnlyCollection<Listing> Listings => _listings.AsReadOnly();

    private Category() { }

    public static Category Create(string name, string slug, Guid gameId, ListingType listingType)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required", nameof(name));
        if (string.IsNullOrWhiteSpace(slug))
            throw new ArgumentException("Slug is required", nameof(slug));

        return new Category
        {
            Name = name,
            Slug = slug.ToLowerInvariant(),
            GameId = gameId,
            ListingType = listingType
        };
    }

    public void Update(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required", nameof(name));

        Name = name;
        Description = description;
        SetUpdated();
    }

    public void SetParentCategory(Category parent)
    {
        if (parent.Id == Id)
            throw new InvalidOperationException("Category cannot be its own parent");

        ParentCategoryId = parent.Id;
        ParentCategory = parent;
        SetUpdated();
    }

    public void RemoveParentCategory()
    {
        ParentCategoryId = null;
        ParentCategory = null;
        SetUpdated();
    }

    public void SetSortOrder(int order)
    {
        SortOrder = order;
        SetUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        SetUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        SetUpdated();
    }

    public bool IsTopLevel() => ParentCategoryId == null;
}

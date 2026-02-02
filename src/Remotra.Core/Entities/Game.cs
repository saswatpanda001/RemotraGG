using Remotra.Core.Common;

namespace Remotra.Core.Entities;

public class Game : BaseEntity, ISoftDelete
{
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? IconUrl { get; private set; }
    public string? BannerUrl { get; private set; }
    public string? Publisher { get; private set; }
    public bool IsActive { get; private set; } = true;
    public int SortOrder { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    // Navigation properties
    private readonly List<Category> _categories = [];
    public IReadOnlyCollection<Category> Categories => _categories.AsReadOnly();

    private readonly List<Listing> _listings = [];
    public IReadOnlyCollection<Listing> Listings => _listings.AsReadOnly();

    private Game() { }

    public static Game Create(string name, string slug, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required", nameof(name));
        if (string.IsNullOrWhiteSpace(slug))
            throw new ArgumentException("Slug is required", nameof(slug));

        return new Game
        {
            Name = name,
            Slug = slug.ToLowerInvariant(),
            Description = description
        };
    }

    public void Update(string name, string? description, string? publisher)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required", nameof(name));

        Name = name;
        Description = description;
        Publisher = publisher;
        SetUpdated();
    }

    public void SetImages(string? iconUrl, string? bannerUrl)
    {
        IconUrl = iconUrl;
        BannerUrl = bannerUrl;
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

    public void AddCategory(Category category)
    {
        if (_categories.Any(c => c.Id == category.Id))
            return;

        _categories.Add(category);
        SetUpdated();
    }

    public void RemoveCategory(Category category)
    {
        var existing = _categories.FirstOrDefault(c => c.Id == category.Id);
        if (existing != null)
        {
            _categories.Remove(existing);
            SetUpdated();
        }
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        IsActive = false;
        SetUpdated();
    }

    public void Restore()
    {
        IsDeleted = false;
        DeletedAt = null;
        SetUpdated();
    }

    public char GetFirstLetter()
    {
        return char.ToUpperInvariant(Name.FirstOrDefault());
    }
}

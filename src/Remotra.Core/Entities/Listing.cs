using Remotra.Core.Common;
using Remotra.Core.Enums;
using Remotra.Core.ValueObjects;

namespace Remotra.Core.Entities;

public class Listing : BaseEntity, ISoftDelete
{
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public Money Price { get; private set; } = null!;
    public ListingType Type { get; private set; }
    public ListingStatus Status { get; private set; } = ListingStatus.Active;
    public DeliveryType DeliveryType { get; private set; }
    public int Stock { get; private set; } = 1;
    public int SoldCount { get; private set; }
    public DateTime? BoostedAt { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    // For automatic delivery (encrypted)
    public string? DeliveryDataEncrypted { get; private set; }

    // For manual delivery instructions
    public string? DeliveryInstructions { get; private set; }

    // Images
    private readonly List<string> _imageUrls = [];
    public IReadOnlyCollection<string> ImageUrls => _imageUrls.AsReadOnly();

    // Relationships
    public Guid SellerId { get; private set; }
    public User Seller { get; private set; } = null!;

    public Guid GameId { get; private set; }
    public Game Game { get; private set; } = null!;

    public Guid CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;

    private readonly List<Order> _orders = [];
    public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();

    private Listing() { }

    public static Listing Create(
        string title,
        string description,
        Money price,
        ListingType type,
        DeliveryType deliveryType,
        Guid sellerId,
        Guid gameId,
        Guid categoryId,
        int stock = 1)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required", nameof(title));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required", nameof(description));
        if (price.Amount <= 0)
            throw new ArgumentException("Price must be greater than zero", nameof(price));
        if (stock < 1)
            throw new ArgumentException("Stock must be at least 1", nameof(stock));

        // Validate delivery type for listing type
        if (deliveryType == DeliveryType.Automatic)
        {
            if (type != ListingType.Voucher && type != ListingType.GameAccount)
                throw new ArgumentException("Automatic delivery is only available for vouchers and game accounts");
        }

        return new Listing
        {
            Title = title,
            Description = description,
            Price = price,
            Type = type,
            DeliveryType = deliveryType,
            SellerId = sellerId,
            GameId = gameId,
            CategoryId = categoryId,
            Stock = stock
        };
    }

    public void Update(string title, string description, Money price)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required", nameof(title));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required", nameof(description));
        if (price.Amount <= 0)
            throw new ArgumentException("Price must be greater than zero", nameof(price));

        Title = title;
        Description = description;
        Price = price;
        SetUpdated();
    }

    public void SetDeliveryData(string encryptedData)
    {
        if (DeliveryType != DeliveryType.Automatic)
            throw new InvalidOperationException("Can only set delivery data for automatic delivery listings");

        DeliveryDataEncrypted = encryptedData;
        SetUpdated();
    }

    public void SetDeliveryInstructions(string instructions)
    {
        DeliveryInstructions = instructions;
        SetUpdated();
    }

    public void AddImage(string imageUrl)
    {
        if (_imageUrls.Count >= 5)
            throw new InvalidOperationException("Maximum 5 images allowed per listing");

        _imageUrls.Add(imageUrl);
        SetUpdated();
    }

    public void RemoveImage(string imageUrl)
    {
        _imageUrls.Remove(imageUrl);
        SetUpdated();
    }

    public void ClearImages()
    {
        _imageUrls.Clear();
        SetUpdated();
    }

    public void SetStock(int stock)
    {
        if (stock < 0)
            throw new ArgumentException("Stock cannot be negative", nameof(stock));

        Stock = stock;
        if (Stock == 0 && Status == ListingStatus.Active)
        {
            Status = ListingStatus.Paused;
        }
        SetUpdated();
    }

    public void DecrementStock()
    {
        if (Stock <= 0)
            throw new InvalidOperationException("No stock available");

        Stock--;
        SoldCount++;

        if (Stock == 0)
        {
            Status = ListingStatus.Paused;
        }
        SetUpdated();
    }

    public void IncrementStock(int amount = 1)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive", nameof(amount));

        Stock += amount;
        SetUpdated();
    }

    public void Activate()
    {
        if (Stock == 0)
            throw new InvalidOperationException("Cannot activate listing with no stock");

        Status = ListingStatus.Active;
        SetUpdated();
    }

    public void Pause()
    {
        Status = ListingStatus.Paused;
        SetUpdated();
    }

    public void MarkAsSold()
    {
        Status = ListingStatus.Sold;
        SetUpdated();
    }

    public void Boost()
    {
        if (Status != ListingStatus.Active)
            throw new InvalidOperationException("Can only boost active listings");

        BoostedAt = DateTime.UtcNow;
        SetUpdated();
    }

    public bool IsBoosted(int boostedWindowHours = 1)
    {
        if (BoostedAt == null) return false;
        return DateTime.UtcNow - BoostedAt.Value < TimeSpan.FromHours(boostedWindowHours);
    }

    public bool IsAvailable() => Status == ListingStatus.Active && Stock > 0;

    public bool SupportsAutoDelivery() => DeliveryType == DeliveryType.Automatic && !string.IsNullOrEmpty(DeliveryDataEncrypted);

    public Money CalculateTransactionFee(int feePercentage = 10)
    {
        return Price.CalculatePercentage(feePercentage);
    }

    public Money CalculateSellerEarnings(int feePercentage = 10)
    {
        return Price.Subtract(CalculateTransactionFee(feePercentage));
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        Status = ListingStatus.Deleted;
        SetUpdated();
    }

    public void Restore()
    {
        IsDeleted = false;
        DeletedAt = null;
        Status = Stock > 0 ? ListingStatus.Active : ListingStatus.Paused;
        SetUpdated();
    }
}

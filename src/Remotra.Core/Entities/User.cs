using Remotra.Core.Common;
using Remotra.Core.Enums;
using Remotra.Core.ValueObjects;

namespace Remotra.Core.Entities;

public class User : BaseEntity, ISoftDelete
{
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string? PhoneNumber { get; private set; }
    public bool PhoneNumberConfirmed { get; private set; }
    public bool EmailConfirmed { get; private set; }
    public string? AvatarUrl { get; private set; }
    public string PreferredLanguage { get; private set; } = "id";
    public Currency PreferredCurrency { get; private set; } = Currency.IDR;
    public KycStatus KycStatus { get; private set; } = KycStatus.None;
    public DateTime? LastLoginAt { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    // Seller-specific properties
    public bool IsSeller { get; private set; }
    public string? SellerBio { get; private set; }
    public decimal SellerRating { get; private set; }
    public int TotalSales { get; private set; }
    public int TotalReviews { get; private set; }
    public DateTime? LastBoostAt { get; private set; }

    // Balance
    public decimal AvailableBalance { get; private set; }
    public decimal PendingBalance { get; private set; }

    // Payment info (stored separately for security, but referenced here)
    public BankAccount? BankAccount { get; private set; }
    public CryptoWallet? CryptoWallet { get; private set; }

    // Navigation properties
    private readonly List<Listing> _listings = [];
    public IReadOnlyCollection<Listing> Listings => _listings.AsReadOnly();

    private readonly List<Order> _buyerOrders = [];
    public IReadOnlyCollection<Order> BuyerOrders => _buyerOrders.AsReadOnly();

    private readonly List<Order> _sellerOrders = [];
    public IReadOnlyCollection<Order> SellerOrders => _sellerOrders.AsReadOnly();

    private readonly List<Review> _reviewsReceived = [];
    public IReadOnlyCollection<Review> ReviewsReceived => _reviewsReceived.AsReadOnly();

    private User() { }

    public static User Create(string username, string email, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username is required", nameof(username));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required", nameof(email));
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash is required", nameof(passwordHash));

        return new User
        {
            Username = username.ToLowerInvariant(),
            Email = email.ToLowerInvariant(),
            PasswordHash = passwordHash
        };
    }

    public void ConfirmEmail()
    {
        EmailConfirmed = true;
        SetUpdated();
    }

    public void SetPhoneNumber(string phoneNumber)
    {
        PhoneNumber = phoneNumber;
        PhoneNumberConfirmed = false;
        SetUpdated();
    }

    public void ConfirmPhoneNumber()
    {
        if (string.IsNullOrWhiteSpace(PhoneNumber))
            throw new InvalidOperationException("Phone number must be set before confirming");

        PhoneNumberConfirmed = true;
        SetUpdated();
    }

    public void EnableSellerMode(string? bio = null)
    {
        if (!PhoneNumberConfirmed)
            throw new InvalidOperationException("Phone number must be verified to become a seller");

        IsSeller = true;
        SellerBio = bio;
        SetUpdated();
    }

    public void UpdateSellerBio(string bio)
    {
        if (!IsSeller)
            throw new InvalidOperationException("User is not a seller");

        SellerBio = bio;
        SetUpdated();
    }

    public void UpdateAvatar(string avatarUrl)
    {
        AvatarUrl = avatarUrl;
        SetUpdated();
    }

    public void UpdatePreferences(string language, Currency currency)
    {
        PreferredLanguage = language;
        PreferredCurrency = currency;
        SetUpdated();
    }

    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        SetUpdated();
    }

    public void SetKycStatus(KycStatus status)
    {
        KycStatus = status;
        SetUpdated();
    }

    public bool CanWithdrawToBank() => KycStatus == KycStatus.Approved;

    public bool HasWithdrawalDelay() => KycStatus != KycStatus.Approved;

    public TimeSpan GetWithdrawalDelay(int nonKycDelayDays = 2) =>
        HasWithdrawalDelay() ? TimeSpan.FromDays(nonKycDelayDays) : TimeSpan.Zero;

    public bool CanBoostListings(int boostIntervalHours = 2)
    {
        if (!IsSeller) return false;
        if (LastBoostAt == null) return true;

        return DateTime.UtcNow - LastBoostAt.Value >= TimeSpan.FromHours(boostIntervalHours);
    }

    public void RecordBoost(int boostIntervalHours = 2)
    {
        if (!CanBoostListings(boostIntervalHours))
            throw new InvalidOperationException($"Cannot boost listings yet. Please wait {boostIntervalHours} hours between boosts.");

        LastBoostAt = DateTime.UtcNow;
        SetUpdated();
    }

    public int GetActiveListingCount() => _listings.Count(l => l.Status == ListingStatus.Active);

    public bool CanCreateListing(int maxListings = 25) => IsSeller && GetActiveListingCount() < maxListings;

    public void AddToAvailableBalance(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive", nameof(amount));

        AvailableBalance += amount;
        SetUpdated();
    }

    public void AddToPendingBalance(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive", nameof(amount));

        PendingBalance += amount;
        SetUpdated();
    }

    public void MovePendingToAvailable(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive", nameof(amount));
        if (amount > PendingBalance)
            throw new InvalidOperationException("Insufficient pending balance");

        PendingBalance -= amount;
        AvailableBalance += amount;
        SetUpdated();
    }

    public void DeductFromAvailableBalance(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive", nameof(amount));
        if (amount > AvailableBalance)
            throw new InvalidOperationException("Insufficient available balance");

        AvailableBalance -= amount;
        SetUpdated();
    }

    public void SetBankAccount(BankAccount bankAccount)
    {
        BankAccount = bankAccount;
        SetUpdated();
    }

    public void SetCryptoWallet(CryptoWallet wallet)
    {
        CryptoWallet = wallet;
        SetUpdated();
    }

    public void UpdateRating(decimal newRating, int totalReviews)
    {
        SellerRating = newRating;
        TotalReviews = totalReviews;
        SetUpdated();
    }

    public void IncrementSales()
    {
        TotalSales++;
        SetUpdated();
    }

    public void UpdatePassword(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new ArgumentException("Password hash is required", nameof(newPasswordHash));

        PasswordHash = newPasswordHash;
        SetUpdated();
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        SetUpdated();
    }

    public void Restore()
    {
        IsDeleted = false;
        DeletedAt = null;
        SetUpdated();
    }
}

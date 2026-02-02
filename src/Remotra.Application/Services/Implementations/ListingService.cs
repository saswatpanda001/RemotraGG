using Microsoft.Extensions.Options;
using Remotra.Application.Common;
using Remotra.Application.DTOs;
using Remotra.Application.Settings;
using Remotra.Core.Entities;
using Remotra.Core.Enums;
using Remotra.Core.Interfaces;
using Remotra.Core.ValueObjects;

namespace Remotra.Application.Services.Implementations;

public class ListingService : IListingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly BusinessSettings _settings;

    public ListingService(IUnitOfWork unitOfWork, IOptions<BusinessSettings> settings)
    {
        _unitOfWork = unitOfWork;
        _settings = settings.Value;
    }

    public async Task<ServiceResult<ListingDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var listing = await _unitOfWork.Listings.GetWithDetailsAsync(id, cancellationToken);
        if (listing == null)
        {
            return ServiceResult<ListingDto>.Fail("Listing not found");
        }

        return ServiceResult<ListingDto>.Ok(MapToDto(listing));
    }

    public async Task<ServiceResult<PagedResult<ListingSummaryDto>>> SearchAsync(ListingSearchRequest request, CancellationToken cancellationToken = default)
    {
        var skip = (request.Page - 1) * request.PageSize;

        var listings = await _unitOfWork.Listings.SearchListingsAsync(
            request.SearchTerm,
            request.GameId,
            request.CategoryId,
            request.Type,
            request.MinPrice,
            request.MaxPrice,
            request.Currency,
            request.OnlyBoosted,
            request.SortBy,
            request.Ascending,
            skip,
            request.PageSize,
            cancellationToken);

        var totalCount = await _unitOfWork.Listings.SearchListingsCountAsync(
            request.SearchTerm,
            request.GameId,
            request.CategoryId,
            request.Type,
            request.MinPrice,
            request.MaxPrice,
            request.Currency,
            cancellationToken);

        var items = listings.Select(MapToSummaryDto).ToList();

        return ServiceResult<PagedResult<ListingSummaryDto>>.Ok(
            new PagedResult<ListingSummaryDto>(items, totalCount, request.Page, request.PageSize));
    }

    public async Task<ServiceResult<IReadOnlyList<ListingSummaryDto>>> GetBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default)
    {
        var listings = await _unitOfWork.Listings.GetBySellerAsync(sellerId, cancellationToken);
        return ServiceResult<IReadOnlyList<ListingSummaryDto>>.Ok(
            listings.Select(MapToSummaryDto).ToList());
    }

    public async Task<ServiceResult<IReadOnlyList<ListingSummaryDto>>> GetBoostedAsync(int count = 20, CancellationToken cancellationToken = default)
    {
        var listings = await _unitOfWork.Listings.GetBoostedListingsAsync(count, cancellationToken);
        return ServiceResult<IReadOnlyList<ListingSummaryDto>>.Ok(
            listings.Select(MapToSummaryDto).ToList());
    }

    public async Task<ServiceResult<IReadOnlyList<ListingSummaryDto>>> GetRecentAsync(int count = 20, CancellationToken cancellationToken = default)
    {
        var listings = await _unitOfWork.Listings.GetRecentListingsAsync(count, cancellationToken);
        return ServiceResult<IReadOnlyList<ListingSummaryDto>>.Ok(
            listings.Select(MapToSummaryDto).ToList());
    }

    public async Task<ServiceResult<ListingDto>> CreateAsync(Guid sellerId, CreateListingRequest request, CancellationToken cancellationToken = default)
    {
        var seller = await _unitOfWork.Users.GetByIdAsync(sellerId, cancellationToken);
        if (seller == null || !seller.IsSeller)
        {
            return ServiceResult<ListingDto>.Fail("User is not a registered seller");
        }

        var activeListingCount = await _unitOfWork.Listings.GetActiveListingCountBySellerAsync(sellerId, cancellationToken);
        if (activeListingCount >= _settings.MaxListingsPerSeller)
        {
            return ServiceResult<ListingDto>.Fail($"Maximum of {_settings.MaxListingsPerSeller} active listings reached");
        }

        var game = await _unitOfWork.Games.GetByIdAsync(request.GameId, cancellationToken);
        if (game == null)
        {
            return ServiceResult<ListingDto>.Fail("Game not found");
        }

        var category = await _unitOfWork.Categories.GetByIdAsync(request.CategoryId, cancellationToken);
        if (category == null || category.GameId != request.GameId)
        {
            return ServiceResult<ListingDto>.Fail("Invalid category for this game");
        }

        var price = Money.Create(request.Price, request.Currency);

        var listing = Listing.Create(
            request.Title,
            request.Description,
            price,
            request.Type,
            request.DeliveryType,
            sellerId,
            request.GameId,
            request.CategoryId,
            request.Stock);

        if (request.DeliveryInstructions != null)
        {
            listing.SetDeliveryInstructions(request.DeliveryInstructions);
        }

        if (request.DeliveryType == DeliveryType.Automatic && request.DeliveryDataEncrypted != null)
        {
            listing.SetDeliveryData(request.DeliveryDataEncrypted);
        }

        if (request.ImageUrls != null)
        {
            foreach (var url in request.ImageUrls)
            {
                listing.AddImage(url);
            }
        }

        await _unitOfWork.Listings.AddAsync(listing, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var createdListing = await _unitOfWork.Listings.GetWithDetailsAsync(listing.Id, cancellationToken);
        return ServiceResult<ListingDto>.Ok(MapToDto(createdListing!));
    }

    public async Task<ServiceResult<ListingDto>> UpdateAsync(Guid sellerId, Guid listingId, UpdateListingRequest request, CancellationToken cancellationToken = default)
    {
        var listing = await _unitOfWork.Listings.GetWithDetailsAsync(listingId, cancellationToken);
        if (listing == null)
        {
            return ServiceResult<ListingDto>.Fail("Listing not found");
        }

        if (listing.SellerId != sellerId)
        {
            return ServiceResult<ListingDto>.Fail("You can only update your own listings");
        }

        // Update title, description, and price together
        var title = request.Title ?? listing.Title;
        var description = request.Description ?? listing.Description;
        var price = request.Price.HasValue && request.Currency.HasValue
            ? Money.Create(request.Price.Value, request.Currency.Value)
            : (request.Price.HasValue
                ? Money.Create(request.Price.Value, listing.Price.Currency)
                : listing.Price);

        listing.Update(title, description, price);

        if (request.Stock.HasValue)
        {
            listing.SetStock(request.Stock.Value);
        }

        if (request.DeliveryInstructions != null)
        {
            listing.SetDeliveryInstructions(request.DeliveryInstructions);
        }

        if (request.DeliveryDataEncrypted != null && listing.DeliveryType == DeliveryType.Automatic)
        {
            listing.SetDeliveryData(request.DeliveryDataEncrypted);
        }

        if (request.IsActive.HasValue)
        {
            if (request.IsActive.Value)
            {
                listing.Activate();
            }
            else
            {
                listing.Pause();
            }
        }

        if (request.ImageUrls != null)
        {
            listing.ClearImages();
            foreach (var url in request.ImageUrls)
            {
                listing.AddImage(url);
            }
        }

        _unitOfWork.Listings.Update(listing);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updatedListing = await _unitOfWork.Listings.GetWithDetailsAsync(listingId, cancellationToken);
        return ServiceResult<ListingDto>.Ok(MapToDto(updatedListing!));
    }

    public async Task<ServiceResult> DeleteAsync(Guid sellerId, Guid listingId, CancellationToken cancellationToken = default)
    {
        var listing = await _unitOfWork.Listings.GetByIdAsync(listingId, cancellationToken);
        if (listing == null)
        {
            return ServiceResult.Fail("Listing not found");
        }

        if (listing.SellerId != sellerId)
        {
            return ServiceResult.Fail("You can only delete your own listings");
        }

        listing.SoftDelete();
        _unitOfWork.Listings.Update(listing);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<ListingDto>> BoostAsync(Guid sellerId, Guid listingId, CancellationToken cancellationToken = default)
    {
        var listing = await _unitOfWork.Listings.GetWithDetailsAsync(listingId, cancellationToken);
        if (listing == null)
        {
            return ServiceResult<ListingDto>.Fail("Listing not found");
        }

        if (listing.SellerId != sellerId)
        {
            return ServiceResult<ListingDto>.Fail("You can only boost your own listings");
        }

        // Check if listing can be boosted (configurable interval)
        var boostInterval = TimeSpan.FromHours(_settings.BoostIntervalHours);
        if (listing.BoostedAt != null && DateTime.UtcNow - listing.BoostedAt.Value < boostInterval)
        {
            var nextBoostTime = listing.BoostedAt.Value.Add(boostInterval);
            return ServiceResult<ListingDto>.Fail($"You can boost this listing again at {nextBoostTime:g}");
        }

        // Check user boost limit
        var seller = await _unitOfWork.Users.GetByIdAsync(sellerId, cancellationToken);
        if (seller != null && !seller.CanBoostListings(_settings.BoostIntervalHours))
        {
            return ServiceResult<ListingDto>.Fail($"You can only boost listings every {_settings.BoostIntervalHours} hours");
        }

        listing.Boost();
        seller?.RecordBoost(_settings.BoostIntervalHours);

        _unitOfWork.Listings.Update(listing);
        if (seller != null)
        {
            _unitOfWork.Users.Update(seller);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<ListingDto>.Ok(MapToDto(listing));
    }

    private static ListingDto MapToDto(Listing listing)
    {
        return new ListingDto
        {
            Id = listing.Id,
            Title = listing.Title,
            Description = listing.Description,
            Price = listing.Price.Amount,
            Currency = listing.Price.Currency.ToString(),
            Type = listing.Type.ToString(),
            Stock = listing.Stock,
            DeliveryType = listing.DeliveryType.ToString(),
            Status = listing.Status.ToString(),
            IsBoosted = listing.IsBoosted(),
            BoostedAt = listing.BoostedAt,
            SoldCount = listing.SoldCount,
            CreatedAt = listing.CreatedAt,
            UpdatedAt = listing.UpdatedAt,
            Seller = new SellerSummaryDto
            {
                Id = listing.Seller.Id,
                Username = listing.Seller.Username,
                AvatarUrl = listing.Seller.AvatarUrl,
                Rating = listing.Seller.SellerRating,
                TotalSales = listing.Seller.TotalSales,
                IsOnline = listing.Seller.LastLoginAt.HasValue &&
                          DateTime.UtcNow - listing.Seller.LastLoginAt.Value < TimeSpan.FromMinutes(5),
                LastSeenAt = listing.Seller.LastLoginAt
            },
            Game = new GameSummaryDto
            {
                Id = listing.Game.Id,
                Name = listing.Game.Name,
                Slug = listing.Game.Slug,
                IconUrl = listing.Game.IconUrl
            },
            Category = listing.Category != null ? new CategorySummaryDto
            {
                Id = listing.Category.Id,
                Name = listing.Category.Name,
                Slug = listing.Category.Slug
            } : null,
            ImageUrls = listing.ImageUrls.ToList()
        };
    }

    private static ListingSummaryDto MapToSummaryDto(Listing listing)
    {
        return new ListingSummaryDto
        {
            Id = listing.Id,
            Title = listing.Title,
            Price = listing.Price.Amount,
            Currency = listing.Price.Currency.ToString(),
            Type = listing.Type.ToString(),
            Stock = listing.Stock,
            IsBoosted = listing.IsBoosted(),
            SoldCount = listing.SoldCount,
            ThumbnailUrl = listing.ImageUrls.FirstOrDefault(),
            Seller = new SellerSummaryDto
            {
                Id = listing.Seller.Id,
                Username = listing.Seller.Username,
                AvatarUrl = listing.Seller.AvatarUrl,
                Rating = listing.Seller.SellerRating,
                TotalSales = listing.Seller.TotalSales,
                IsOnline = listing.Seller.LastLoginAt.HasValue &&
                          DateTime.UtcNow - listing.Seller.LastLoginAt.Value < TimeSpan.FromMinutes(5),
                LastSeenAt = listing.Seller.LastLoginAt
            },
            GameName = listing.Game.Name,
            CategoryName = listing.Category?.Name
        };
    }
}

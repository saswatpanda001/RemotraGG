using Microsoft.EntityFrameworkCore;
using Remotra.Core.Entities;
using Remotra.Core.Enums;
using Remotra.Core.Interfaces.Repositories;

namespace Remotra.Infrastructure.Data.Repositories;

public class ListingRepository : BaseRepository<Listing>, IListingRepository
{
    public ListingRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Listing?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(l => l.Seller)
            .Include(l => l.Game)
            .Include(l => l.Category)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Listing>> GetBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(l => l.SellerId == sellerId)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Listing>> GetByGameAsync(Guid gameId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(l => l.GameId == gameId && l.Status == ListingStatus.Active)
            .OrderByDescending(l => l.BoostedAt)
            .ThenByDescending(l => l.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Listing>> GetByCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(l => l.CategoryId == categoryId && l.Status == ListingStatus.Active)
            .OrderByDescending(l => l.BoostedAt)
            .ThenByDescending(l => l.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetActiveListingCountBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(l => l.SellerId == sellerId && l.Status == ListingStatus.Active, cancellationToken);
    }

    public async Task<IReadOnlyList<Listing>> SearchListingsAsync(
        string? searchTerm,
        Guid? gameId,
        Guid? categoryId,
        ListingType? type,
        decimal? minPrice,
        decimal? maxPrice,
        Currency? currency,
        bool? onlyBoosted,
        string sortBy,
        bool ascending,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        var query = BuildSearchQuery(searchTerm, gameId, categoryId, type, minPrice, maxPrice, currency, onlyBoosted);

        query = sortBy.ToLowerInvariant() switch
        {
            "price" => ascending ? query.OrderBy(l => l.Price.Amount) : query.OrderByDescending(l => l.Price.Amount),
            "rating" => ascending ? query.OrderBy(l => l.Seller.SellerRating) : query.OrderByDescending(l => l.Seller.SellerRating),
            "sales" => ascending ? query.OrderBy(l => l.SoldCount) : query.OrderByDescending(l => l.SoldCount),
            _ => query.OrderByDescending(l => l.BoostedAt).ThenByDescending(l => l.CreatedAt)
        };

        return await query
            .Include(l => l.Seller)
            .Include(l => l.Game)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> SearchListingsCountAsync(
        string? searchTerm,
        Guid? gameId,
        Guid? categoryId,
        ListingType? type,
        decimal? minPrice,
        decimal? maxPrice,
        Currency? currency,
        CancellationToken cancellationToken = default)
    {
        var query = BuildSearchQuery(searchTerm, gameId, categoryId, type, minPrice, maxPrice, currency, null);
        return await query.CountAsync(cancellationToken);
    }

    private IQueryable<Listing> BuildSearchQuery(
        string? searchTerm,
        Guid? gameId,
        Guid? categoryId,
        ListingType? type,
        decimal? minPrice,
        decimal? maxPrice,
        Currency? currency,
        bool? onlyBoosted)
    {
        var query = _dbSet.Where(l => l.Status == ListingStatus.Active);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLowerInvariant();
            query = query.Where(l =>
                l.Title.ToLower().Contains(term) ||
                l.Description.ToLower().Contains(term));
        }

        if (gameId.HasValue)
            query = query.Where(l => l.GameId == gameId.Value);

        if (categoryId.HasValue)
            query = query.Where(l => l.CategoryId == categoryId.Value);

        if (type.HasValue)
            query = query.Where(l => l.Type == type.Value);

        if (minPrice.HasValue)
            query = query.Where(l => l.Price.Amount >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(l => l.Price.Amount <= maxPrice.Value);

        if (currency.HasValue)
            query = query.Where(l => l.Price.Currency == currency.Value);

        if (onlyBoosted == true)
            query = query.Where(l => l.BoostedAt != null && l.BoostedAt > DateTime.UtcNow.AddHours(-1));

        return query;
    }

    public async Task<IReadOnlyList<Listing>> GetBoostedListingsAsync(int count, CancellationToken cancellationToken = default)
    {
        var cutoff = DateTime.UtcNow.AddHours(-1);
        return await _dbSet
            .Where(l => l.Status == ListingStatus.Active && l.BoostedAt != null && l.BoostedAt > cutoff)
            .Include(l => l.Seller)
            .Include(l => l.Game)
            .OrderByDescending(l => l.BoostedAt)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Listing>> GetRecentListingsAsync(int count, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(l => l.Status == ListingStatus.Active)
            .Include(l => l.Seller)
            .Include(l => l.Game)
            .OrderByDescending(l => l.CreatedAt)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Listing>> GetPopularListingsAsync(int count, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(l => l.Status == ListingStatus.Active)
            .Include(l => l.Seller)
            .Include(l => l.Game)
            .OrderByDescending(l => l.SoldCount)
            .Take(count)
            .ToListAsync(cancellationToken);
    }
}

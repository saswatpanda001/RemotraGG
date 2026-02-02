using Microsoft.EntityFrameworkCore;
using Remotra.Core.Entities;
using Remotra.Core.Interfaces.Repositories;

namespace Remotra.Infrastructure.Data.Repositories;

public class ReviewRepository : BaseRepository<Review>, IReviewRepository
{
    public ReviewRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Review?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(r => r.OrderId == orderId, cancellationToken);
    }

    public async Task<IReadOnlyList<Review>> GetBySellerAsync(Guid sellerId, int? skip = null, int? take = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Where(r => r.SellerId == sellerId)
            .Include(r => r.Reviewer)
            .Include(r => r.Listing)
            .OrderByDescending(r => r.CreatedAt);

        if (skip.HasValue)
            query = (IOrderedQueryable<Review>)query.Skip(skip.Value);

        if (take.HasValue)
            query = (IOrderedQueryable<Review>)query.Take(take.Value);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Review>> GetByReviewerAsync(Guid reviewerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(r => r.ReviewerId == reviewerId)
            .Include(r => r.Seller)
            .Include(r => r.Listing)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Review>> GetByListingAsync(Guid listingId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(r => r.ListingId == listingId)
            .Include(r => r.Reviewer)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<(decimal AverageRating, int TotalReviews)> GetSellerRatingStatsAsync(Guid sellerId, CancellationToken cancellationToken = default)
    {
        var reviews = await _dbSet
            .Where(r => r.SellerId == sellerId)
            .ToListAsync(cancellationToken);

        if (reviews.Count == 0)
            return (0, 0);

        var average = (decimal)reviews.Average(r => r.Rating);
        return (Math.Round(average, 2), reviews.Count);
    }

    public async Task<IReadOnlyList<Review>> GetRecentReviewsAsync(int count, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(r => r.Reviewer)
            .Include(r => r.Seller)
            .Include(r => r.Listing)
            .OrderByDescending(r => r.CreatedAt)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<int, int>> GetRatingDistributionBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default)
    {
        var reviews = await _dbSet
            .Where(r => r.SellerId == sellerId)
            .GroupBy(r => r.Rating)
            .Select(g => new { Rating = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var distribution = new Dictionary<int, int>
        {
            { 1, 0 }, { 2, 0 }, { 3, 0 }, { 4, 0 }, { 5, 0 }
        };

        foreach (var item in reviews)
        {
            distribution[item.Rating] = item.Count;
        }

        return distribution;
    }
}

using Remotra.Core.Entities;

namespace Remotra.Core.Interfaces.Repositories;

public interface IReviewRepository : IRepository<Review>
{
    Task<Review?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Review>> GetBySellerAsync(Guid sellerId, int? skip = null, int? take = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Review>> GetByReviewerAsync(Guid reviewerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Review>> GetByListingAsync(Guid listingId, CancellationToken cancellationToken = default);
    Task<(decimal AverageRating, int TotalReviews)> GetSellerRatingStatsAsync(Guid sellerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Review>> GetRecentReviewsAsync(int count, CancellationToken cancellationToken = default);
    Task<Dictionary<int, int>> GetRatingDistributionBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default);
}

using Remotra.Core.Entities;
using Remotra.Core.Enums;

namespace Remotra.Core.Interfaces.Repositories;

public interface IListingRepository : IRepository<Listing>
{
    Task<Listing?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Listing>> GetBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Listing>> GetByGameAsync(Guid gameId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Listing>> GetByCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default);
    Task<int> GetActiveListingCountBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Listing>> SearchListingsAsync(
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
        CancellationToken cancellationToken = default);

    Task<int> SearchListingsCountAsync(
        string? searchTerm,
        Guid? gameId,
        Guid? categoryId,
        ListingType? type,
        decimal? minPrice,
        decimal? maxPrice,
        Currency? currency,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Listing>> GetBoostedListingsAsync(int count, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Listing>> GetRecentListingsAsync(int count, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Listing>> GetPopularListingsAsync(int count, CancellationToken cancellationToken = default);
}

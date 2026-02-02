using Remotra.Application.Common;
using Remotra.Application.DTOs;

namespace Remotra.Application.Services;

public interface IListingService
{
    Task<ServiceResult<ListingDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceResult<PagedResult<ListingSummaryDto>>> SearchAsync(ListingSearchRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<IReadOnlyList<ListingSummaryDto>>> GetBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default);
    Task<ServiceResult<IReadOnlyList<ListingSummaryDto>>> GetBoostedAsync(int count = 20, CancellationToken cancellationToken = default);
    Task<ServiceResult<IReadOnlyList<ListingSummaryDto>>> GetRecentAsync(int count = 20, CancellationToken cancellationToken = default);
    Task<ServiceResult<ListingDto>> CreateAsync(Guid sellerId, CreateListingRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<ListingDto>> UpdateAsync(Guid sellerId, Guid listingId, UpdateListingRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteAsync(Guid sellerId, Guid listingId, CancellationToken cancellationToken = default);
    Task<ServiceResult<ListingDto>> BoostAsync(Guid sellerId, Guid listingId, CancellationToken cancellationToken = default);
}

using Remotra.Application.Common;
using Remotra.Application.DTOs;

namespace Remotra.Application.Services;

public interface IReviewService
{
    Task<ServiceResult<ReviewDto>> CreateAsync(Guid buyerId, CreateReviewRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<PagedResult<ReviewDto>>> GetBySellerAsync(Guid sellerId, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<ServiceResult<ReviewDto>> AddSellerResponseAsync(Guid sellerId, Guid reviewId, AddSellerResponseRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<SellerRatingDto>> GetSellerRatingAsync(Guid sellerId, CancellationToken cancellationToken = default);
    Task<ServiceResult<IReadOnlyList<ReviewSummaryDto>>> GetRecentAsync(int count = 10, CancellationToken cancellationToken = default);
}

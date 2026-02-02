using Remotra.Application.Common;
using Remotra.Application.DTOs;

namespace Remotra.Application.Services;

public interface IUserService
{
    Task<ServiceResult<UserProfileDto>> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<SellerProfileDto>> GetSellerProfileAsync(Guid sellerId, CancellationToken cancellationToken = default);
    Task<ServiceResult<UserProfileDto>> UpdateProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult> BecomeSellerAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<UserStatsDto>> GetStatsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<IReadOnlyList<KycDocumentDto>>> GetKycDocumentsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<KycDocumentDto>> SubmitKycAsync(Guid userId, SubmitKycRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult> RecordLoginAsync(Guid userId, CancellationToken cancellationToken = default);
}

using Remotra.Application.Common;
using Remotra.Application.DTOs;

namespace Remotra.Application.Services;

public interface IDisputeService
{
    Task<ServiceResult<DisputeDto>> OpenAsync(Guid userId, OpenDisputeRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<DisputeDto>> GetByIdAsync(Guid userId, Guid disputeId, CancellationToken cancellationToken = default);
    Task<ServiceResult<IReadOnlyList<DisputeSummaryDto>>> GetUserDisputesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<DisputeDto>> AddEvidenceAsync(Guid userId, Guid disputeId, AddDisputeEvidenceRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<DisputeDto>> AddMessageAsync(Guid userId, Guid disputeId, AddDisputeMessageRequest request, CancellationToken cancellationToken = default);

    // Admin methods
    Task<ServiceResult<IReadOnlyList<DisputeSummaryDto>>> GetPendingDisputesAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<DisputeDto>> ResolveAsync(Guid adminId, Guid disputeId, ResolveDisputeRequest request, CancellationToken cancellationToken = default);
}

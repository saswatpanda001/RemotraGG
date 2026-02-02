using Remotra.Core.Entities;

namespace Remotra.Core.Interfaces.Repositories;

public interface IKycDocumentRepository : IRepository<KycDocument>
{
    Task<KycDocument?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<KycDocument?> GetLatestByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<KycDocument>> GetPendingVerificationsAsync(CancellationToken cancellationToken = default);
    Task<bool> HasApprovedKycAsync(Guid userId, CancellationToken cancellationToken = default);
}

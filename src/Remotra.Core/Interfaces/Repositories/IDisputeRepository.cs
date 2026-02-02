using Remotra.Core.Entities;
using Remotra.Core.Enums;

namespace Remotra.Core.Interfaces.Repositories;

public interface IDisputeRepository : IRepository<Dispute>
{
    Task<Dispute?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<Dispute?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Dispute>> GetOpenDisputesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Dispute>> GetByStatusAsync(DisputeStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Dispute>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Dispute>> GetExpiredDisputesAsync(CancellationToken cancellationToken = default);
    Task<int> GetOpenDisputeCountAsync(CancellationToken cancellationToken = default);
}

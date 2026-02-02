using Remotra.Core.Entities;
using Remotra.Core.Enums;

namespace Remotra.Core.Interfaces.Repositories;

public interface IWithdrawalRepository : IRepository<Withdrawal>
{
    Task<IReadOnlyList<Withdrawal>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Withdrawal>> GetByStatusAsync(WithdrawalStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Withdrawal>> GetPendingWithdrawalsReadyForProcessingAsync(CancellationToken cancellationToken = default);
    Task<decimal> GetTotalWithdrawnByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<decimal> GetPendingWithdrawalAmountByUserAsync(Guid userId, CancellationToken cancellationToken = default);
}

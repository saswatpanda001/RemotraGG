using Remotra.Core.Entities;
using Remotra.Core.Enums;

namespace Remotra.Core.Interfaces.Repositories;

public interface IEscrowRepository : IRepository<Escrow>
{
    Task<Escrow?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<Escrow?> GetWithTransactionsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Escrow>> GetByBuyerAsync(Guid buyerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Escrow>> GetBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Escrow>> GetByStatusAsync(EscrowStatus status, CancellationToken cancellationToken = default);
    Task<decimal> GetTotalHeldAmountAsync(CancellationToken cancellationToken = default);
    Task<decimal> GetTotalReleasedAmountAsync(DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default);
}

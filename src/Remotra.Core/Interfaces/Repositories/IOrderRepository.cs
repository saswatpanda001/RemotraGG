using Remotra.Core.Entities;
using Remotra.Core.Enums;

namespace Remotra.Core.Interfaces.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken = default);
    Task<Order?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetByBuyerAsync(Guid buyerId, OrderStatus? status = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetBySellerAsync(Guid sellerId, OrderStatus? status = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetPendingAutoConfirmOrdersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetOrdersToAutoConfirmAsync(DateTime before, CancellationToken cancellationToken = default);
    Task<int> GetCompletedOrderCountBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Order>> GetOrdersAsync(
        Guid? buyerId,
        Guid? sellerId,
        OrderStatus? status,
        DateTime? fromDate,
        DateTime? toDate,
        int skip,
        int take,
        CancellationToken cancellationToken = default);
}

using Microsoft.EntityFrameworkCore;
using Remotra.Core.Entities;
using Remotra.Core.Enums;
using Remotra.Core.Interfaces.Repositories;

namespace Remotra.Infrastructure.Data.Repositories;

public class OrderRepository : BaseRepository<Order>, IOrderRepository
{
    public OrderRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Order?> GetByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(o => o.OrderNumber == orderNumber, cancellationToken);
    }

    public async Task<Order?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(o => o.Listing)
                .ThenInclude(l => l.Game)
            .Include(o => o.Buyer)
            .Include(o => o.Seller)
            .Include(o => o.Escrow)
            .Include(o => o.Dispute)
            .Include(o => o.Review)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetByBuyerAsync(Guid buyerId, OrderStatus? status = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(o => o.BuyerId == buyerId);

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        return await query
            .Include(o => o.Listing)
                .ThenInclude(l => l.Game)
            .Include(o => o.Seller)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetBySellerAsync(Guid sellerId, OrderStatus? status = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(o => o.SellerId == sellerId);

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        return await query
            .Include(o => o.Listing)
                .ThenInclude(l => l.Game)
            .Include(o => o.Buyer)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetPendingAutoConfirmOrdersAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(o => o.Status == OrderStatus.Delivered && o.AutoConfirmAt <= DateTime.UtcNow)
            .Include(o => o.Escrow)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetOrdersToAutoConfirmAsync(DateTime before, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(o => o.Status == OrderStatus.Delivered && o.AutoConfirmAt <= before)
            .Include(o => o.Escrow)
            .Include(o => o.Seller)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCompletedOrderCountBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(o => o.SellerId == sellerId && o.Status == OrderStatus.Completed, cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetOrdersAsync(
        Guid? buyerId,
        Guid? sellerId,
        OrderStatus? status,
        DateTime? fromDate,
        DateTime? toDate,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsQueryable();

        if (buyerId.HasValue)
            query = query.Where(o => o.BuyerId == buyerId.Value);

        if (sellerId.HasValue)
            query = query.Where(o => o.SellerId == sellerId.Value);

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        if (fromDate.HasValue)
            query = query.Where(o => o.CreatedAt >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(o => o.CreatedAt <= toDate.Value);

        return await query
            .Include(o => o.Listing)
            .Include(o => o.Buyer)
            .Include(o => o.Seller)
            .OrderByDescending(o => o.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }
}

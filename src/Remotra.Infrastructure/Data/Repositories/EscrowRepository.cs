using Microsoft.EntityFrameworkCore;
using Remotra.Core.Entities;
using Remotra.Core.Enums;
using Remotra.Core.Interfaces.Repositories;

namespace Remotra.Infrastructure.Data.Repositories;

public class EscrowRepository : BaseRepository<Escrow>, IEscrowRepository
{
    public EscrowRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Escrow?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(e => e.OrderId == orderId, cancellationToken);
    }

    public async Task<Escrow?> GetWithTransactionsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(e => e.Transactions)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Escrow>> GetByBuyerAsync(Guid buyerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(e => e.BuyerId == buyerId)
            .Include(e => e.Order)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Escrow>> GetBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(e => e.SellerId == sellerId)
            .Include(e => e.Order)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Escrow>> GetByStatusAsync(EscrowStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(e => e.Status == status)
            .Include(e => e.Order)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<decimal> GetTotalHeldAmountAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(e => e.Status == EscrowStatus.Held)
            .SumAsync(e => e.Amount.Amount, cancellationToken);
    }

    public async Task<decimal> GetTotalReleasedAmountAsync(DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(e => e.Status == EscrowStatus.Released);

        if (fromDate.HasValue)
            query = query.Where(e => e.ReleasedAt >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(e => e.ReleasedAt <= toDate.Value);

        return await query.SumAsync(e => e.SellerAmount.Amount, cancellationToken);
    }
}

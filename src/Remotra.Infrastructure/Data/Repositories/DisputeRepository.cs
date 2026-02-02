using Microsoft.EntityFrameworkCore;
using Remotra.Core.Entities;
using Remotra.Core.Enums;
using Remotra.Core.Interfaces.Repositories;

namespace Remotra.Infrastructure.Data.Repositories;

public class DisputeRepository : BaseRepository<Dispute>, IDisputeRepository
{
    public DisputeRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Dispute?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(d => d.OrderId == orderId, cancellationToken);
    }

    public async Task<Dispute?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(d => d.Order)
                .ThenInclude(o => o.Listing)
            .Include(d => d.Buyer)
            .Include(d => d.Seller)
            .Include(d => d.OpenedBy)
            .Include(d => d.Evidence)
            .Include(d => d.DisputeMessages)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Dispute>> GetOpenDisputesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(d => d.Status == DisputeStatus.Open || d.Status == DisputeStatus.UnderReview)
            .Include(d => d.Order)
            .Include(d => d.Buyer)
            .Include(d => d.Seller)
            .OrderBy(d => d.DeadlineAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Dispute>> GetByStatusAsync(DisputeStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(d => d.Status == status)
            .Include(d => d.Order)
            .Include(d => d.Buyer)
            .Include(d => d.Seller)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Dispute>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(d => d.BuyerId == userId || d.SellerId == userId)
            .Include(d => d.Order)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Dispute>> GetExpiredDisputesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(d => (d.Status == DisputeStatus.Open || d.Status == DisputeStatus.UnderReview) &&
                        d.DeadlineAt < DateTime.UtcNow)
            .Include(d => d.Order)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetOpenDisputeCountAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(d =>
            d.Status == DisputeStatus.Open || d.Status == DisputeStatus.UnderReview,
            cancellationToken);
    }
}

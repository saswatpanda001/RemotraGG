using Microsoft.EntityFrameworkCore;
using Remotra.Core.Entities;
using Remotra.Core.Enums;
using Remotra.Core.Interfaces.Repositories;

namespace Remotra.Infrastructure.Data.Repositories;

public class WithdrawalRepository : BaseRepository<Withdrawal>, IWithdrawalRepository
{
    public WithdrawalRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Withdrawal>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Withdrawal>> GetByStatusAsync(WithdrawalStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(w => w.Status == status)
            .Include(w => w.User)
            .OrderBy(w => w.ScheduledReleaseAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Withdrawal>> GetPendingWithdrawalsReadyForProcessingAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(w => w.Status == WithdrawalStatus.Pending && w.ScheduledReleaseAt <= DateTime.UtcNow)
            .Include(w => w.User)
            .OrderBy(w => w.ScheduledReleaseAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<decimal> GetTotalWithdrawnByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(w => w.UserId == userId && w.Status == WithdrawalStatus.Completed)
            .SumAsync(w => w.NetAmount.Amount, cancellationToken);
    }

    public async Task<decimal> GetPendingWithdrawalAmountByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(w => w.UserId == userId &&
                       (w.Status == WithdrawalStatus.Pending || w.Status == WithdrawalStatus.Processing))
            .SumAsync(w => w.Amount.Amount, cancellationToken);
    }
}

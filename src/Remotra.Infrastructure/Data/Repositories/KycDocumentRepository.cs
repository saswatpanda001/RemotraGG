using Microsoft.EntityFrameworkCore;
using Remotra.Core.Entities;
using Remotra.Core.Interfaces.Repositories;

namespace Remotra.Infrastructure.Data.Repositories;

public class KycDocumentRepository : BaseRepository<KycDocument>, IKycDocumentRepository
{
    public KycDocumentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<KycDocument?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(k => k.UserId == userId)
            .OrderByDescending(k => k.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<KycDocument?> GetLatestByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(k => k.UserId == userId)
            .OrderByDescending(k => k.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<KycDocument>> GetPendingVerificationsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(k => k.VerificationStatus == KycVerificationStatus.Pending ||
                       k.VerificationStatus == KycVerificationStatus.Processing)
            .Include(k => k.User)
            .OrderBy(k => k.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasApprovedKycAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(k =>
            k.UserId == userId && k.VerificationStatus == KycVerificationStatus.Approved,
            cancellationToken);
    }
}

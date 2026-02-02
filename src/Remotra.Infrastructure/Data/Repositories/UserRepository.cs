using Microsoft.EntityFrameworkCore;
using Remotra.Core.Entities;
using Remotra.Core.Enums;
using Remotra.Core.Interfaces.Repositories;

namespace Remotra.Infrastructure.Data.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    private readonly ApplicationDbContext _appContext;

    public UserRepository(ApplicationDbContext context) : base(context)
    {
        _appContext = context;
    }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Username == username.ToLowerInvariant(), cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant(), cancellationToken);
    }

    public async Task<User?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber, cancellationToken);
    }

    public async Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(u => u.Username == username.ToLowerInvariant(), cancellationToken);
    }

    public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(u => u.Email == email.ToLowerInvariant(), cancellationToken);
    }

    public async Task<User?> GetWithListingsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(u => u.Listings.Where(l => !l.IsDeleted))
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User?> GetWithOrdersAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(u => u.BuyerOrders)
            .Include(u => u.SellerOrders)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<User>> GetTopSellersAsync(int count, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(u => u.IsSeller)
            .OrderByDescending(u => u.SellerRating)
            .ThenByDescending(u => u.TotalSales)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<UserStats?> GetUserStatsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        // Run all count queries in parallel for better performance
        var totalOrdersTask = _appContext.Set<Order>()
            .CountAsync(o => o.BuyerId == userId || o.SellerId == userId, cancellationToken);

        var pendingOrdersTask = _appContext.Set<Order>()
            .CountAsync(o => (o.BuyerId == userId || o.SellerId == userId) &&
                (o.Status == OrderStatus.Pending || o.Status == OrderStatus.Paid || o.Status == OrderStatus.Delivered),
                cancellationToken);

        var totalListingsTask = _appContext.Set<Listing>()
            .CountAsync(l => l.SellerId == userId && !l.IsDeleted, cancellationToken);

        var activeListingsTask = _appContext.Set<Listing>()
            .CountAsync(l => l.SellerId == userId && !l.IsDeleted && l.Status == ListingStatus.Active,
                cancellationToken);

        var unreadMessagesTask = _appContext.Set<Message>()
            .CountAsync(m => m.RecipientId == userId && !m.IsRead, cancellationToken);

        var openDisputesTask = _appContext.Set<Dispute>()
            .CountAsync(d => d.OpenedById == userId && d.Status != DisputeStatus.Closed,
                cancellationToken);

        await Task.WhenAll(
            totalOrdersTask,
            pendingOrdersTask,
            totalListingsTask,
            activeListingsTask,
            unreadMessagesTask,
            openDisputesTask);

        return new UserStats(
            await totalOrdersTask,
            await pendingOrdersTask,
            await totalListingsTask,
            await activeListingsTask,
            await unreadMessagesTask,
            await openDisputesTask);
    }
}

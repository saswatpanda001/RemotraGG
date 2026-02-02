using Remotra.Core.Entities;

namespace Remotra.Core.Interfaces.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default);
    Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetWithListingsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> GetWithOrdersAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<User>> GetTopSellersAsync(int count, CancellationToken cancellationToken = default);
    Task<UserStats?> GetUserStatsAsync(Guid userId, CancellationToken cancellationToken = default);
}

public record UserStats(
    int TotalOrders,
    int PendingOrders,
    int TotalListings,
    int ActiveListings,
    int UnreadMessages,
    int OpenDisputes);

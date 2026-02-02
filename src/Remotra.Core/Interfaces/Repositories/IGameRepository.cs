using Remotra.Core.Entities;

namespace Remotra.Core.Interfaces.Repositories;

public interface IGameRepository : IRepository<Game>
{
    Task<Game?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Game>> GetActiveGamesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Game>> GetGamesWithCategoriesAsync(CancellationToken cancellationToken = default);
    Task<Game?> GetWithCategoriesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Game>> SearchGamesAsync(string searchTerm, CancellationToken cancellationToken = default);
    Task<Dictionary<char, List<Game>>> GetGamesGroupedByLetterAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Game>> GetPopularGamesAsync(int count, CancellationToken cancellationToken = default);
}

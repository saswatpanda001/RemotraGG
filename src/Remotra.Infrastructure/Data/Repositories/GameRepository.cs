using Microsoft.EntityFrameworkCore;
using Remotra.Core.Entities;
using Remotra.Core.Interfaces.Repositories;

namespace Remotra.Infrastructure.Data.Repositories;

public class GameRepository : BaseRepository<Game>, IGameRepository
{
    public GameRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Game?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(g => g.Slug == slug.ToLowerInvariant(), cancellationToken);
    }

    public async Task<IReadOnlyList<Game>> GetActiveGamesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(g => g.IsActive)
            .OrderBy(g => g.SortOrder)
            .ThenBy(g => g.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Game>> GetGamesWithCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(g => g.Categories.Where(c => c.IsActive))
            .Where(g => g.IsActive)
            .OrderBy(g => g.SortOrder)
            .ThenBy(g => g.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Game?> GetWithCategoriesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(g => g.Categories.Where(c => c.IsActive).OrderBy(c => c.SortOrder))
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Game>> SearchGamesAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        var term = searchTerm.ToLowerInvariant();
        return await _dbSet
            .Where(g => g.IsActive && (
                g.Name.ToLower().Contains(term) ||
                (g.Description != null && g.Description.ToLower().Contains(term))))
            .OrderBy(g => g.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<char, List<Game>>> GetGamesGroupedByLetterAsync(CancellationToken cancellationToken = default)
    {
        var games = await _dbSet
            .Where(g => g.IsActive)
            .OrderBy(g => g.Name)
            .ToListAsync(cancellationToken);

        return games
            .GroupBy(g => char.ToUpperInvariant(g.Name.FirstOrDefault()))
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    public async Task<IReadOnlyList<Game>> GetPopularGamesAsync(int count, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(g => g.IsActive)
            .OrderByDescending(g => g.Listings.Count(l => !l.IsDeleted))
            .Take(count)
            .ToListAsync(cancellationToken);
    }
}

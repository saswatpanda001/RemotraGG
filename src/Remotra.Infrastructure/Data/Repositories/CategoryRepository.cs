using Microsoft.EntityFrameworkCore;
using Remotra.Core.Entities;
using Remotra.Core.Interfaces.Repositories;

namespace Remotra.Infrastructure.Data.Repositories;

public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Category?> GetBySlugAsync(string slug, Guid gameId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(
            c => c.Slug == slug.ToLowerInvariant() && c.GameId == gameId,
            cancellationToken);
    }

    public async Task<IReadOnlyList<Category>> GetByGameAsync(Guid gameId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.GameId == gameId && c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Category>> GetTopLevelCategoriesAsync(Guid gameId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.GameId == gameId && c.ParentCategoryId == null && c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Category>> GetSubCategoriesAsync(Guid parentCategoryId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.ParentCategoryId == parentCategoryId && c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Category?> GetWithSubCategoriesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.SubCategories.Where(sc => sc.IsActive).OrderBy(sc => sc.SortOrder))
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }
}

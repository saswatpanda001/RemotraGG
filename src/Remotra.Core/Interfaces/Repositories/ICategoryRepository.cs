using Remotra.Core.Entities;

namespace Remotra.Core.Interfaces.Repositories;

public interface ICategoryRepository : IRepository<Category>
{
    Task<Category?> GetBySlugAsync(string slug, Guid gameId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Category>> GetByGameAsync(Guid gameId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Category>> GetTopLevelCategoriesAsync(Guid gameId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Category>> GetSubCategoriesAsync(Guid parentCategoryId, CancellationToken cancellationToken = default);
    Task<Category?> GetWithSubCategoriesAsync(Guid id, CancellationToken cancellationToken = default);
}

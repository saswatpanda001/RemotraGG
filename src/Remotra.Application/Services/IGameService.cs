using Remotra.Application.Common;
using Remotra.Application.DTOs;

namespace Remotra.Application.Services;

public interface IGameService
{
    Task<ServiceResult<IReadOnlyList<GameListItemDto>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<IReadOnlyList<GamesByLetterDto>>> GetGroupedByLetterAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<GameDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceResult<GameDto>> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<ServiceResult<IReadOnlyList<CategoryDto>>> GetCategoriesAsync(Guid gameId, CancellationToken cancellationToken = default);
    Task<ServiceResult<GameDto>> CreateAsync(CreateGameRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<GameDto>> UpdateAsync(Guid id, UpdateGameRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<CategoryDto>> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<IReadOnlyList<GameListItemDto>>> GetPopularAsync(int count = 10, CancellationToken cancellationToken = default);
}

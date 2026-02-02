using Remotra.Application.Common;
using Remotra.Application.DTOs;
using Remotra.Core.Entities;
using Remotra.Core.Interfaces;

namespace Remotra.Application.Services.Implementations;

public class GameService : IGameService
{
    private readonly IUnitOfWork _unitOfWork;

    public GameService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<IReadOnlyList<GameListItemDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var games = await _unitOfWork.Games.GetActiveGamesAsync(cancellationToken);
        return ServiceResult<IReadOnlyList<GameListItemDto>>.Ok(
            games.Select(MapToListItemDto).ToList());
    }

    public async Task<ServiceResult<IReadOnlyList<GamesByLetterDto>>> GetGroupedByLetterAsync(CancellationToken cancellationToken = default)
    {
        var games = await _unitOfWork.Games.GetActiveGamesAsync(cancellationToken);

        var grouped = games
            .GroupBy(g => g.Name.Length > 0 ? char.ToUpper(g.Name[0]).ToString() : "#")
            .OrderBy(g => g.Key)
            .Select(g => new GamesByLetterDto
            {
                Letter = g.Key,
                Games = g.OrderBy(game => game.Name).Select(MapToListItemDto).ToList()
            })
            .ToList();

        return ServiceResult<IReadOnlyList<GamesByLetterDto>>.Ok(grouped);
    }

    public async Task<ServiceResult<GameDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var game = await _unitOfWork.Games.GetWithCategoriesAsync(id, cancellationToken);
        if (game == null)
        {
            return ServiceResult<GameDto>.Fail("Game not found");
        }

        var listingCount = await _unitOfWork.Listings.CountAsync(l => l.GameId == id && l.Status == Core.Enums.ListingStatus.Active, cancellationToken);

        return ServiceResult<GameDto>.Ok(MapToDto(game, listingCount));
    }

    public async Task<ServiceResult<GameDto>> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var game = await _unitOfWork.Games.GetBySlugAsync(slug, cancellationToken);
        if (game == null)
        {
            return ServiceResult<GameDto>.Fail("Game not found");
        }

        game = await _unitOfWork.Games.GetWithCategoriesAsync(game.Id, cancellationToken);
        var listingCount = await _unitOfWork.Listings.CountAsync(l => l.GameId == game!.Id && l.Status == Core.Enums.ListingStatus.Active, cancellationToken);

        return ServiceResult<GameDto>.Ok(MapToDto(game!, listingCount));
    }

    public async Task<ServiceResult<IReadOnlyList<CategoryDto>>> GetCategoriesAsync(Guid gameId, CancellationToken cancellationToken = default)
    {
        var game = await _unitOfWork.Games.GetByIdAsync(gameId, cancellationToken);
        if (game == null)
        {
            return ServiceResult<IReadOnlyList<CategoryDto>>.Fail("Game not found");
        }

        var categories = await _unitOfWork.Categories.GetByGameAsync(gameId, cancellationToken);

        var rootCategories = categories
            .Where(c => c.ParentCategoryId == null)
            .Select(c => MapCategoryWithChildren(c, categories))
            .ToList();

        return ServiceResult<IReadOnlyList<CategoryDto>>.Ok(rootCategories);
    }

    public async Task<ServiceResult<GameDto>> CreateAsync(CreateGameRequest request, CancellationToken cancellationToken = default)
    {
        var existingGame = await _unitOfWork.Games.FirstOrDefaultAsync(
            g => g.Name.ToLower() == request.Name.ToLower(), cancellationToken);

        if (existingGame != null)
        {
            return ServiceResult<GameDto>.Fail("A game with this name already exists");
        }

        var slug = GenerateSlug(request.Name);
        var game = Game.Create(request.Name, slug, request.Description);

        if (request.IconUrl != null || request.BannerUrl != null)
        {
            game.SetImages(request.IconUrl, request.BannerUrl);
        }

        await _unitOfWork.Games.AddAsync(game, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<GameDto>.Ok(MapToDto(game, 0));
    }

    private static string GenerateSlug(string name)
    {
        return name.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("'", "")
            .Replace("\"", "");
    }

    public async Task<ServiceResult<GameDto>> UpdateAsync(Guid id, UpdateGameRequest request, CancellationToken cancellationToken = default)
    {
        var game = await _unitOfWork.Games.GetWithCategoriesAsync(id, cancellationToken);
        if (game == null)
        {
            return ServiceResult<GameDto>.Fail("Game not found");
        }

        if (request.Name != null && request.Name != game.Name)
        {
            var existingGame = await _unitOfWork.Games.FirstOrDefaultAsync(
                g => g.Name.ToLower() == request.Name.ToLower() && g.Id != id, cancellationToken);

            if (existingGame != null)
            {
                return ServiceResult<GameDto>.Fail("A game with this name already exists");
            }

            game.Update(request.Name, request.Description ?? game.Description, game.Publisher);
        }
        else if (request.Description != null)
        {
            game.Update(game.Name, request.Description, game.Publisher);
        }

        if (request.IconUrl != null || request.BannerUrl != null)
        {
            game.SetImages(
                request.IconUrl ?? game.IconUrl,
                request.BannerUrl ?? game.BannerUrl);
        }

        if (request.IsActive.HasValue)
        {
            if (request.IsActive.Value)
            {
                game.Activate();
            }
            else
            {
                game.Deactivate();
            }
        }

        _unitOfWork.Games.Update(game);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var listingCount = await _unitOfWork.Listings.CountAsync(l => l.GameId == id && l.Status == Core.Enums.ListingStatus.Active, cancellationToken);
        return ServiceResult<GameDto>.Ok(MapToDto(game, listingCount));
    }

    public async Task<ServiceResult<CategoryDto>> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var game = await _unitOfWork.Games.GetByIdAsync(request.GameId, cancellationToken);
        if (game == null)
        {
            return ServiceResult<CategoryDto>.Fail("Game not found");
        }

        if (request.ParentCategoryId.HasValue)
        {
            var parentCategory = await _unitOfWork.Categories.GetByIdAsync(request.ParentCategoryId.Value, cancellationToken);
            if (parentCategory == null || parentCategory.GameId != request.GameId)
            {
                return ServiceResult<CategoryDto>.Fail("Invalid parent category");
            }
        }

        var slug = GenerateSlug(request.Name);
        var category = Category.Create(request.Name, slug, request.GameId, request.ListingType);

        if (request.Description != null)
        {
            category.Update(request.Name, request.Description);
        }

        if (request.ParentCategoryId.HasValue)
        {
            var parentCategory = await _unitOfWork.Categories.GetByIdAsync(request.ParentCategoryId.Value, cancellationToken);
            if (parentCategory != null)
            {
                category.SetParentCategory(parentCategory);
            }
        }

        await _unitOfWork.Categories.AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<CategoryDto>.Ok(new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            ListingCount = 0,
            ParentCategoryId = category.ParentCategoryId,
            SubCategories = new List<CategoryDto>()
        });
    }

    public async Task<ServiceResult<IReadOnlyList<GameListItemDto>>> GetPopularAsync(int count = 10, CancellationToken cancellationToken = default)
    {
        var games = await _unitOfWork.Games.GetPopularGamesAsync(count, cancellationToken);
        return ServiceResult<IReadOnlyList<GameListItemDto>>.Ok(
            games.Select(MapToListItemDto).ToList());
    }

    private static GameListItemDto MapToListItemDto(Game game)
    {
        return new GameListItemDto
        {
            Id = game.Id,
            Name = game.Name,
            Slug = game.Slug,
            IconUrl = game.IconUrl,
            ListingCount = game.Listings?.Count ?? 0,
            FirstLetter = game.Name.Length > 0 ? char.ToUpper(game.Name[0]).ToString() : "#"
        };
    }

    private static GameDto MapToDto(Game game, int listingCount)
    {
        return new GameDto
        {
            Id = game.Id,
            Name = game.Name,
            Slug = game.Slug,
            Description = game.Description,
            IconUrl = game.IconUrl,
            BannerUrl = game.BannerUrl,
            IsActive = game.IsActive,
            ListingCount = listingCount,
            CreatedAt = game.CreatedAt,
            Categories = game.Categories?.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                ParentCategoryId = c.ParentCategoryId
            }).ToList() ?? new List<CategoryDto>()
        };
    }

    private static CategoryDto MapCategoryWithChildren(Category category, IReadOnlyList<Category> allCategories)
    {
        var children = allCategories
            .Where(c => c.ParentCategoryId == category.Id)
            .Select(c => MapCategoryWithChildren(c, allCategories))
            .ToList();

        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            ListingCount = category.Listings?.Count ?? 0,
            ParentCategoryId = category.ParentCategoryId,
            SubCategories = children
        };
    }
}

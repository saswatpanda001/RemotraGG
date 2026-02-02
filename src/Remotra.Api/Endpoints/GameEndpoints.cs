using Microsoft.AspNetCore.Mvc;
using Remotra.Application.DTOs;
using Remotra.Application.Services;

namespace Remotra.Api.Endpoints;

public static class GameEndpoints
{
    public static RouteGroupBuilder MapGameEndpoints(this RouteGroupBuilder group)
    {
        var games = group.MapGroup("/games").WithTags("Games");

        games.MapGet("/", GetAllGames)
            .AllowAnonymous()
            .WithName("GetAllGames");

        games.MapGet("/grouped", GetGamesGroupedByLetter)
            .AllowAnonymous()
            .WithName("GetGamesGroupedByLetter");

        games.MapGet("/popular", GetPopularGames)
            .AllowAnonymous()
            .WithName("GetPopularGames");

        games.MapGet("/{id:guid}", GetGameById)
            .AllowAnonymous()
            .WithName("GetGameById");

        games.MapGet("/slug/{slug}", GetGameBySlug)
            .AllowAnonymous()
            .WithName("GetGameBySlug");

        games.MapGet("/{gameId:guid}/categories", GetGameCategories)
            .AllowAnonymous()
            .WithName("GetGameCategories");

        games.MapPost("/", CreateGame)
            .RequireAuthorization("RequireAdmin")
            .WithName("CreateGame");

        games.MapPut("/{id:guid}", UpdateGame)
            .RequireAuthorization("RequireAdmin")
            .WithName("UpdateGame");

        games.MapPost("/categories", CreateCategory)
            .RequireAuthorization("RequireAdmin")
            .WithName("CreateCategory");

        return group;
    }

    private static async Task<IResult> GetAllGames(
        IGameService gameService,
        CancellationToken cancellationToken)
    {
        var result = await gameService.GetAllAsync(cancellationToken);
        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetGamesGroupedByLetter(
        IGameService gameService,
        CancellationToken cancellationToken)
    {
        var result = await gameService.GetGroupedByLetterAsync(cancellationToken);
        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetPopularGames(
        int? count,
        IGameService gameService,
        CancellationToken cancellationToken)
    {
        var result = await gameService.GetPopularAsync(Math.Min(count ?? 10, 50), cancellationToken);
        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetGameById(
        Guid id,
        IGameService gameService,
        CancellationToken cancellationToken)
    {
        var result = await gameService.GetByIdAsync(id, cancellationToken);
        if (!result.Success)
        {
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetGameBySlug(
        string slug,
        IGameService gameService,
        CancellationToken cancellationToken)
    {
        var result = await gameService.GetBySlugAsync(slug, cancellationToken);
        if (!result.Success)
        {
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetGameCategories(
        Guid gameId,
        IGameService gameService,
        CancellationToken cancellationToken)
    {
        var result = await gameService.GetCategoriesAsync(gameId, cancellationToken);
        if (!result.Success)
        {
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> CreateGame(
        [FromBody] CreateGameRequest request,
        IGameService gameService,
        CancellationToken cancellationToken)
    {
        var result = await gameService.CreateAsync(request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Created($"/api/v1/games/{result.Data!.Id}", result.Data);
    }

    private static async Task<IResult> UpdateGame(
        Guid id,
        [FromBody] UpdateGameRequest request,
        IGameService gameService,
        CancellationToken cancellationToken)
    {
        var result = await gameService.UpdateAsync(id, request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> CreateCategory(
        [FromBody] CreateCategoryRequest request,
        IGameService gameService,
        CancellationToken cancellationToken)
    {
        var result = await gameService.CreateCategoryAsync(request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Created($"/api/v1/games/{request.GameId}/categories", result.Data);
    }
}

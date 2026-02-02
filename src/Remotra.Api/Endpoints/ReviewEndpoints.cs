using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Remotra.Application.DTOs;
using Remotra.Application.Services;

namespace Remotra.Api.Endpoints;

public static class ReviewEndpoints
{
    public static RouteGroupBuilder MapReviewEndpoints(this RouteGroupBuilder group)
    {
        var reviews = group.MapGroup("/reviews").WithTags("Reviews");

        reviews.MapPost("/", CreateReview)
            .RequireAuthorization()
            .WithName("CreateReview");

        reviews.MapGet("/seller/{sellerId:guid}", GetSellerReviews)
            .AllowAnonymous()
            .WithName("GetSellerReviews");

        reviews.MapGet("/seller/{sellerId:guid}/rating", GetSellerRating)
            .AllowAnonymous()
            .WithName("GetSellerRating");

        reviews.MapPost("/{id:guid}/response", AddSellerResponse)
            .RequireAuthorization("RequireSeller")
            .WithName("AddSellerResponse");

        reviews.MapGet("/recent", GetRecentReviews)
            .AllowAnonymous()
            .WithName("GetRecentReviews");

        return group;
    }

    private static async Task<IResult> CreateReview(
        ClaimsPrincipal user,
        [FromBody] CreateReviewRequest request,
        IReviewService reviewService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await reviewService.CreateAsync(userId.Value, request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Created($"/api/v1/reviews/{result.Data!.Id}", result.Data);
    }

    private static async Task<IResult> GetSellerReviews(
        Guid sellerId,
        int? page,
        int? pageSize,
        IReviewService reviewService,
        CancellationToken cancellationToken)
    {
        var result = await reviewService.GetBySellerAsync(
            sellerId,
            page ?? 1,
            Math.Min(pageSize ?? 20, 50),
            cancellationToken);

        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetSellerRating(
        Guid sellerId,
        IReviewService reviewService,
        CancellationToken cancellationToken)
    {
        var result = await reviewService.GetSellerRatingAsync(sellerId, cancellationToken);
        if (!result.Success)
        {
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> AddSellerResponse(
        Guid id,
        ClaimsPrincipal user,
        [FromBody] AddSellerResponseRequest request,
        IReviewService reviewService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await reviewService.AddSellerResponseAsync(userId.Value, id, request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetRecentReviews(
        int? count,
        IReviewService reviewService,
        CancellationToken cancellationToken)
    {
        var result = await reviewService.GetRecentAsync(Math.Min(count ?? 10, 50), cancellationToken);
        return Results.Ok(result.Data);
    }

    private static Guid? GetUserId(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirstValue("app_user_id");
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return null;
        }
        return userId;
    }
}

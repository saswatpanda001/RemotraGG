using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Remotra.Application.DTOs;
using Remotra.Application.Services;
using Remotra.Core.Enums;

namespace Remotra.Api.Endpoints;

public static class ListingEndpoints
{
    public static RouteGroupBuilder MapListingEndpoints(this RouteGroupBuilder group)
    {
        var listings = group.MapGroup("/listings").WithTags("Listings");

        listings.MapGet("/", GetListings)
            .AllowAnonymous()
            .WithName("GetListings");

        listings.MapGet("/{id:guid}", GetListingById)
            .AllowAnonymous()
            .WithName("GetListingById");

        listings.MapPost("/", CreateListing)
            .RequireAuthorization("RequireSeller")
            .WithName("CreateListing");

        listings.MapPut("/{id:guid}", UpdateListing)
            .RequireAuthorization("RequireSeller")
            .WithName("UpdateListing");

        listings.MapDelete("/{id:guid}", DeleteListing)
            .RequireAuthorization("RequireSeller")
            .WithName("DeleteListing");

        listings.MapPost("/{id:guid}/boost", BoostListing)
            .RequireAuthorization("RequireSeller")
            .WithName("BoostListing");

        listings.MapGet("/my", GetMyListings)
            .RequireAuthorization("RequireSeller")
            .WithName("GetMyListings");

        listings.MapGet("/boosted", GetBoostedListings)
            .AllowAnonymous()
            .WithName("GetBoostedListings");

        listings.MapGet("/recent", GetRecentListings)
            .AllowAnonymous()
            .WithName("GetRecentListings");

        listings.MapGet("/seller/{sellerId:guid}", GetSellerListings)
            .AllowAnonymous()
            .WithName("GetSellerListings");

        return group;
    }

    private static async Task<IResult> GetListings(
        [AsParameters] ListingSearchParams searchParams,
        IListingService listingService,
        CancellationToken cancellationToken)
    {
        var request = new ListingSearchRequest
        {
            SearchTerm = searchParams.q,
            GameId = searchParams.gameId,
            CategoryId = searchParams.categoryId,
            Type = searchParams.type,
            MinPrice = searchParams.minPrice,
            MaxPrice = searchParams.maxPrice,
            Currency = searchParams.currency,
            OnlyBoosted = searchParams.boosted,
            SortBy = searchParams.sortBy ?? "recent",
            Ascending = searchParams.asc ?? false,
            Page = searchParams.page ?? 1,
            PageSize = Math.Min(searchParams.pageSize ?? 20, 50)
        };

        var result = await listingService.SearchAsync(request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetListingById(
        Guid id,
        IListingService listingService,
        CancellationToken cancellationToken)
    {
        var result = await listingService.GetByIdAsync(id, cancellationToken);
        if (!result.Success)
        {
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> CreateListing(
        ClaimsPrincipal user,
        [FromBody] CreateListingRequest request,
        IListingService listingService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await listingService.CreateAsync(userId.Value, request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Created($"/api/v1/listings/{result.Data!.Id}", result.Data);
    }

    private static async Task<IResult> UpdateListing(
        Guid id,
        ClaimsPrincipal user,
        [FromBody] UpdateListingRequest request,
        IListingService listingService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await listingService.UpdateAsync(userId.Value, id, request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> DeleteListing(
        Guid id,
        ClaimsPrincipal user,
        IListingService listingService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await listingService.DeleteAsync(userId.Value, id, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.NoContent();
    }

    private static async Task<IResult> BoostListing(
        Guid id,
        ClaimsPrincipal user,
        IListingService listingService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await listingService.BoostAsync(userId.Value, id, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetMyListings(
        ClaimsPrincipal user,
        IListingService listingService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await listingService.GetBySellerAsync(userId.Value, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetBoostedListings(
        int? count,
        IListingService listingService,
        CancellationToken cancellationToken)
    {
        var result = await listingService.GetBoostedAsync(Math.Min(count ?? 20, 50), cancellationToken);
        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetRecentListings(
        int? count,
        IListingService listingService,
        CancellationToken cancellationToken)
    {
        var result = await listingService.GetRecentAsync(Math.Min(count ?? 20, 50), cancellationToken);
        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetSellerListings(
        Guid sellerId,
        IListingService listingService,
        CancellationToken cancellationToken)
    {
        var result = await listingService.GetBySellerAsync(sellerId, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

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

public class ListingSearchParams
{
    public string? q { get; set; }
    public Guid? gameId { get; set; }
    public Guid? categoryId { get; set; }
    public ListingType? type { get; set; }
    public decimal? minPrice { get; set; }
    public decimal? maxPrice { get; set; }
    public Currency? currency { get; set; }
    public bool? boosted { get; set; }
    public string? sortBy { get; set; }
    public bool? asc { get; set; }
    public int? page { get; set; }
    public int? pageSize { get; set; }
}

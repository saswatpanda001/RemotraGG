using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Remotra.Application.DTOs;
using Remotra.Application.Services;

namespace Remotra.Api.Endpoints;

public static class UserEndpoints
{
    public static RouteGroupBuilder MapUserEndpoints(this RouteGroupBuilder group)
    {
        var users = group.MapGroup("/users").WithTags("Users");

        users.MapGet("/profile", GetMyProfile)
            .RequireAuthorization()
            .WithName("GetMyProfile");

        users.MapGet("/stats", GetMyStats)
            .RequireAuthorization()
            .WithName("GetMyStats");

        users.MapGet("/seller/{sellerId:guid}", GetSellerProfile)
            .AllowAnonymous()
            .WithName("GetSellerProfile");

        users.MapPut("/profile", UpdateProfile)
            .RequireAuthorization()
            .WithName("UpdateProfile");

        users.MapPost("/become-seller", BecomeSeller)
            .RequireAuthorization()
            .WithName("BecomeSeller");

        users.MapGet("/kyc", GetKycDocuments)
            .RequireAuthorization()
            .WithName("GetKycDocuments");

        users.MapPost("/kyc", SubmitKyc)
            .RequireAuthorization()
            .WithName("SubmitKyc");

        return group;
    }

    private static async Task<IResult> GetMyProfile(
        ClaimsPrincipal user,
        IUserService userService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await userService.GetProfileAsync(userId.Value, cancellationToken);
        if (!result.Success)
        {
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetMyStats(
        ClaimsPrincipal user,
        IUserService userService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await userService.GetStatsAsync(userId.Value, cancellationToken);
        if (!result.Success)
        {
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetSellerProfile(
        Guid sellerId,
        IUserService userService,
        CancellationToken cancellationToken)
    {
        var result = await userService.GetSellerProfileAsync(sellerId, cancellationToken);
        if (!result.Success)
        {
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> UpdateProfile(
        ClaimsPrincipal user,
        [FromBody] UpdateProfileRequest request,
        IUserService userService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await userService.UpdateProfileAsync(userId.Value, request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> BecomeSeller(
        ClaimsPrincipal user,
        IUserService userService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await userService.BecomeSellerAsync(userId.Value, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(new { Message = "You are now a seller" });
    }

    private static async Task<IResult> GetKycDocuments(
        ClaimsPrincipal user,
        IUserService userService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await userService.GetKycDocumentsAsync(userId.Value, cancellationToken);
        return Results.Ok(result.Data);
    }

    private static async Task<IResult> SubmitKyc(
        ClaimsPrincipal user,
        [FromBody] SubmitKycRequest request,
        IUserService userService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await userService.SubmitKycAsync(userId.Value, request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Created($"/api/v1/users/kyc/{result.Data!.Id}", result.Data);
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

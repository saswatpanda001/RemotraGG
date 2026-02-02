using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Remotra.Application.DTOs;
using Remotra.Application.Services;

namespace Remotra.Api.Endpoints;

public static class DisputeEndpoints
{
    public static RouteGroupBuilder MapDisputeEndpoints(this RouteGroupBuilder group)
    {
        var disputes = group.MapGroup("/disputes").WithTags("Disputes");

        disputes.MapPost("/", OpenDispute)
            .RequireAuthorization()
            .WithName("OpenDispute");

        disputes.MapGet("/{id:guid}", GetDisputeById)
            .RequireAuthorization()
            .WithName("GetDisputeById");

        disputes.MapGet("/my", GetMyDisputes)
            .RequireAuthorization()
            .WithName("GetMyDisputes");

        disputes.MapPost("/{id:guid}/evidence", AddEvidence)
            .RequireAuthorization()
            .WithName("AddEvidence");

        disputes.MapPost("/{id:guid}/messages", AddDisputeMessage)
            .RequireAuthorization()
            .WithName("AddDisputeMessage");

        disputes.MapGet("/pending", GetPendingDisputes)
            .RequireAuthorization("RequireAdmin")
            .WithName("GetPendingDisputes");

        disputes.MapPost("/{id:guid}/resolve", ResolveDispute)
            .RequireAuthorization("RequireAdmin")
            .WithName("ResolveDispute");

        return group;
    }

    private static async Task<IResult> OpenDispute(
        ClaimsPrincipal user,
        [FromBody] OpenDisputeRequest request,
        IDisputeService disputeService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await disputeService.OpenAsync(userId.Value, request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Created($"/api/v1/disputes/{result.Data!.Id}", result.Data);
    }

    private static async Task<IResult> GetDisputeById(
        Guid id,
        ClaimsPrincipal user,
        IDisputeService disputeService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await disputeService.GetByIdAsync(userId.Value, id, cancellationToken);
        if (!result.Success)
        {
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetMyDisputes(
        ClaimsPrincipal user,
        IDisputeService disputeService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await disputeService.GetUserDisputesAsync(userId.Value, cancellationToken);
        return Results.Ok(result.Data);
    }

    private static async Task<IResult> AddEvidence(
        Guid id,
        ClaimsPrincipal user,
        [FromBody] AddDisputeEvidenceRequest request,
        IDisputeService disputeService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await disputeService.AddEvidenceAsync(userId.Value, id, request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> AddDisputeMessage(
        Guid id,
        ClaimsPrincipal user,
        [FromBody] AddDisputeMessageRequest request,
        IDisputeService disputeService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await disputeService.AddMessageAsync(userId.Value, id, request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetPendingDisputes(
        IDisputeService disputeService,
        CancellationToken cancellationToken)
    {
        var result = await disputeService.GetPendingDisputesAsync(cancellationToken);
        return Results.Ok(result.Data);
    }

    private static async Task<IResult> ResolveDispute(
        Guid id,
        ClaimsPrincipal user,
        [FromBody] ResolveDisputeRequest request,
        IDisputeService disputeService,
        CancellationToken cancellationToken)
    {
        var adminId = GetUserId(user);
        if (adminId == null)
        {
            return Results.Unauthorized();
        }

        var result = await disputeService.ResolveAsync(adminId.Value, id, request, cancellationToken);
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

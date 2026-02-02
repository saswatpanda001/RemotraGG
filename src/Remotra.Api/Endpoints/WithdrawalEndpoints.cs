using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Remotra.Application.DTOs;
using Remotra.Application.Services;

namespace Remotra.Api.Endpoints;

public static class WithdrawalEndpoints
{
    public static RouteGroupBuilder MapWithdrawalEndpoints(this RouteGroupBuilder group)
    {
        var withdrawals = group.MapGroup("/withdrawals").WithTags("Withdrawals");

        withdrawals.MapPost("/", RequestWithdrawal)
            .RequireAuthorization("RequireSeller")
            .WithName("RequestWithdrawal");

        withdrawals.MapGet("/", GetMyWithdrawals)
            .RequireAuthorization("RequireSeller")
            .WithName("GetMyWithdrawals");

        withdrawals.MapGet("/balance", GetBalanceInfo)
            .RequireAuthorization("RequireSeller")
            .WithName("GetBalanceInfo");

        withdrawals.MapGet("/{id:guid}", GetWithdrawalById)
            .RequireAuthorization()
            .WithName("GetWithdrawalById");

        withdrawals.MapPost("/{id:guid}/cancel", CancelWithdrawal)
            .RequireAuthorization()
            .WithName("CancelWithdrawal");

        withdrawals.MapPost("/bank-account", SaveBankAccount)
            .RequireAuthorization("RequireKyc")
            .WithName("SaveBankAccount");

        withdrawals.MapPost("/crypto-wallet", SaveCryptoWallet)
            .RequireAuthorization()
            .WithName("SaveCryptoWallet");

        return group;
    }

    private static async Task<IResult> RequestWithdrawal(
        ClaimsPrincipal user,
        [FromBody] RequestWithdrawalRequest request,
        IWithdrawalService withdrawalService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await withdrawalService.RequestAsync(userId.Value, request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Created($"/api/v1/withdrawals/{result.Data!.Id}", result.Data);
    }

    private static async Task<IResult> GetMyWithdrawals(
        ClaimsPrincipal user,
        IWithdrawalService withdrawalService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await withdrawalService.GetUserWithdrawalsAsync(userId.Value, cancellationToken);
        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetBalanceInfo(
        ClaimsPrincipal user,
        IWithdrawalService withdrawalService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await withdrawalService.GetBalanceInfoAsync(userId.Value, cancellationToken);
        if (!result.Success)
        {
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetWithdrawalById(
        Guid id,
        ClaimsPrincipal user,
        IWithdrawalService withdrawalService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await withdrawalService.GetByIdAsync(userId.Value, id, cancellationToken);
        if (!result.Success)
        {
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> CancelWithdrawal(
        Guid id,
        ClaimsPrincipal user,
        IWithdrawalService withdrawalService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await withdrawalService.CancelAsync(userId.Value, id, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(new { Message = "Withdrawal cancelled successfully" });
    }

    private static async Task<IResult> SaveBankAccount(
        ClaimsPrincipal user,
        [FromBody] SaveBankAccountRequest request,
        IWithdrawalService withdrawalService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await withdrawalService.SaveBankAccountAsync(userId.Value, request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(new { Message = "Bank account saved successfully" });
    }

    private static async Task<IResult> SaveCryptoWallet(
        ClaimsPrincipal user,
        [FromBody] SaveCryptoWalletRequest request,
        IWithdrawalService withdrawalService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await withdrawalService.SaveCryptoWalletAsync(userId.Value, request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(new { Message = "Crypto wallet saved successfully" });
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

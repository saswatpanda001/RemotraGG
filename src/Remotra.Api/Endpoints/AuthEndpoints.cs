using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Remotra.Core.Interfaces.Services;

namespace Remotra.Api.Endpoints;

public static class AuthEndpoints
{
    public static RouteGroupBuilder MapAuthEndpoints(this RouteGroupBuilder group)
    {
        var auth = group.MapGroup("/auth").WithTags("Authentication");

        auth.MapPost("/register", Register)
            .AllowAnonymous()
            .WithName("Register")
            .Produces<AuthResponse>(StatusCodes.Status200OK)
            .Produces<ErrorDto>(StatusCodes.Status400BadRequest);

        auth.MapPost("/login", Login)
            .AllowAnonymous()
            .WithName("Login")
            .Produces<AuthResponse>(StatusCodes.Status200OK)
            .Produces<ErrorDto>(StatusCodes.Status401Unauthorized);

        auth.MapPost("/refresh", RefreshToken)
            .AllowAnonymous()
            .WithName("RefreshToken")
            .Produces<AuthResponse>(StatusCodes.Status200OK)
            .Produces<ErrorDto>(StatusCodes.Status401Unauthorized);

        auth.MapPost("/logout", Logout)
            .RequireAuthorization()
            .WithName("Logout")
            .Produces(StatusCodes.Status200OK);

        auth.MapGet("/me", GetCurrentUser)
            .RequireAuthorization()
            .WithName("GetCurrentUser")
            .Produces<UserResponse>(StatusCodes.Status200OK);

        auth.MapPost("/confirm-email", ConfirmEmail)
            .AllowAnonymous()
            .WithName("ConfirmEmail")
            .Produces(StatusCodes.Status200OK)
            .Produces<ErrorDto>(StatusCodes.Status400BadRequest);

        auth.MapPost("/forgot-password", ForgotPassword)
            .AllowAnonymous()
            .WithName("ForgotPassword")
            .Produces(StatusCodes.Status200OK);

        auth.MapPost("/reset-password", ResetPassword)
            .AllowAnonymous()
            .WithName("ResetPassword")
            .Produces(StatusCodes.Status200OK)
            .Produces<ErrorDto>(StatusCodes.Status400BadRequest);

        auth.MapPost("/change-password", ChangePassword)
            .RequireAuthorization()
            .WithName("ChangePassword")
            .Produces(StatusCodes.Status200OK)
            .Produces<ErrorDto>(StatusCodes.Status400BadRequest);

        return group;
    }

    private static async Task<IResult> Register(
        [FromBody] RegisterRequestDto request,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.RegisterAsync(new RegisterRequest
        {
            Username = request.Username,
            Email = request.Email,
            Password = request.Password,
            PhoneNumber = request.PhoneNumber
        }, cancellationToken);

        if (!result.Success)
        {
            if (result.Errors != null)
            {
                return Results.BadRequest(new { Errors = result.Errors });
            }
            return Results.BadRequest(new ErrorDto(result.Error ?? "Registration failed"));
        }

        return Results.Ok(new AuthResponse
        {
            AccessToken = result.AccessToken!,
            RefreshToken = result.RefreshToken!,
            ExpiresAt = result.ExpiresAt!.Value,
            User = MapUserResponse(result.User!)
        });
    }

    private static async Task<IResult> Login(
        [FromBody] LoginRequestDto request,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(new LoginRequest
        {
            EmailOrUsername = request.EmailOrUsername,
            Password = request.Password
        }, cancellationToken);

        if (!result.Success)
        {
            return Results.Unauthorized();
        }

        return Results.Ok(new AuthResponse
        {
            AccessToken = result.AccessToken!,
            RefreshToken = result.RefreshToken!,
            ExpiresAt = result.ExpiresAt!.Value,
            User = MapUserResponse(result.User!)
        });
    }

    private static async Task<IResult> RefreshToken(
        [FromBody] RefreshTokenRequestDto request,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.RefreshTokenAsync(request.RefreshToken, cancellationToken);

        if (!result.Success)
        {
            return Results.Unauthorized();
        }

        return Results.Ok(new AuthResponse
        {
            AccessToken = result.AccessToken!,
            RefreshToken = result.RefreshToken!,
            ExpiresAt = result.ExpiresAt!.Value,
            User = MapUserResponse(result.User!)
        });
    }

    private static async Task<IResult> Logout(
        ClaimsPrincipal user,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        await authService.RevokeTokenAsync(userId, cancellationToken);
        return Results.Ok();
    }

    private static async Task<IResult> GetCurrentUser(
        ClaimsPrincipal user,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var appUser = await authService.GetCurrentUserAsync(userId, cancellationToken);
        if (appUser == null)
        {
            return Results.NotFound();
        }

        return Results.Ok(new UserResponse
        {
            Id = appUser.Id,
            Username = appUser.Username,
            Email = appUser.Email,
            PhoneNumber = appUser.PhoneNumber,
            EmailConfirmed = appUser.EmailConfirmed,
            PhoneNumberConfirmed = appUser.PhoneNumberConfirmed,
            IsSeller = appUser.IsSeller,
            AvatarUrl = appUser.AvatarUrl,
            KycStatus = appUser.KycStatus.ToString(),
            SellerRating = appUser.SellerRating,
            TotalSales = appUser.TotalSales,
            AvailableBalance = appUser.AvailableBalance,
            PendingBalance = appUser.PendingBalance
        });
    }

    private static async Task<IResult> ConfirmEmail(
        [FromBody] ConfirmEmailRequestDto request,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.ConfirmEmailAsync(request.UserId, request.Token, cancellationToken);
        if (!result)
        {
            return Results.BadRequest(new ErrorDto("Invalid or expired token"));
        }

        return Results.Ok();
    }

    private static async Task<IResult> ForgotPassword(
        [FromBody] ForgotPasswordRequestDto request,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        await authService.SendPasswordResetAsync(request.Email, cancellationToken);
        return Results.Ok(); // Always return OK to not reveal if email exists
    }

    private static async Task<IResult> ResetPassword(
        [FromBody] ResetPasswordRequestDto request,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.ResetPasswordAsync(
            request.UserId,
            request.Token,
            request.NewPassword,
            cancellationToken);

        if (!result)
        {
            return Results.BadRequest(new ErrorDto("Invalid or expired token"));
        }

        return Results.Ok();
    }

    private static async Task<IResult> ChangePassword(
        ClaimsPrincipal user,
        [FromBody] ChangePasswordRequestDto request,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await authService.ChangePasswordAsync(
            userId,
            request.CurrentPassword,
            request.NewPassword,
            cancellationToken);

        if (!result)
        {
            return Results.BadRequest(new ErrorDto("Current password is incorrect"));
        }

        return Results.Ok();
    }

    private static UserResponse MapUserResponse(UserDto user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        PhoneNumber = user.PhoneNumber,
        EmailConfirmed = user.EmailConfirmed,
        PhoneNumberConfirmed = user.PhoneNumberConfirmed,
        IsSeller = user.IsSeller,
        AvatarUrl = user.AvatarUrl,
        KycStatus = user.KycStatus,
        SellerRating = user.SellerRating,
        TotalSales = user.TotalSales
    };
}

// DTOs
public record RegisterRequestDto(string Username, string Email, string Password, string? PhoneNumber);
public record LoginRequestDto(string EmailOrUsername, string Password);
public record RefreshTokenRequestDto(string RefreshToken);
public record ConfirmEmailRequestDto(string UserId, string Token);
public record ForgotPasswordRequestDto(string Email);
public record ResetPasswordRequestDto(string UserId, string Token, string NewPassword);
public record ChangePasswordRequestDto(string CurrentPassword, string NewPassword);
public record ErrorDto(string Message);

public class AuthResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserResponse User { get; set; } = null!;
}

public class UserResponse
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public bool EmailConfirmed { get; set; }
    public bool PhoneNumberConfirmed { get; set; }
    public bool IsSeller { get; set; }
    public string? AvatarUrl { get; set; }
    public string KycStatus { get; set; } = string.Empty;
    public decimal SellerRating { get; set; }
    public int TotalSales { get; set; }
    public decimal AvailableBalance { get; set; }
    public decimal PendingBalance { get; set; }
}

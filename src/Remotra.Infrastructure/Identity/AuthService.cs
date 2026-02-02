using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Remotra.Core.Entities;
using Remotra.Core.Enums;
using Remotra.Core.Interfaces;
using Remotra.Core.Interfaces.Services;

namespace Remotra.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly JwtSettings _jwtSettings;
    private readonly IEmailService _emailService;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IUnitOfWork unitOfWork,
        IOptions<JwtSettings> jwtSettings,
        IEmailService emailService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _unitOfWork = unitOfWork;
        _jwtSettings = jwtSettings.Value;
        _emailService = emailService;
    }

    public async Task<AuthResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        // Check if username exists
        if (await _unitOfWork.Users.UsernameExistsAsync(request.Username, cancellationToken))
        {
            return AuthResult.Failed("Username already exists");
        }

        // Check if email exists
        if (await _unitOfWork.Users.EmailExistsAsync(request.Email, cancellationToken))
        {
            return AuthResult.Failed("Email already exists");
        }

        // Create Identity user
        var identityUser = new ApplicationUser
        {
            UserName = request.Username.ToLowerInvariant(),
            Email = request.Email.ToLowerInvariant(),
            PhoneNumber = request.PhoneNumber
        };

        var result = await _userManager.CreateAsync(identityUser, request.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description });
            return AuthResult.Failed(errors);
        }

        // Create app user
        var passwordHash = _userManager.PasswordHasher.HashPassword(identityUser, request.Password);
        var appUser = User.Create(request.Username, request.Email, passwordHash);

        if (!string.IsNullOrEmpty(request.PhoneNumber))
        {
            appUser.SetPhoneNumber(request.PhoneNumber);
        }

        await _unitOfWork.Users.AddAsync(appUser, cancellationToken);

        // Link identity user to app user
        identityUser.AppUserId = appUser.Id;
        await _userManager.UpdateAsync(identityUser);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Generate email confirmation token
        var emailToken = await _userManager.GenerateEmailConfirmationTokenAsync(identityUser);
        var confirmationLink = $"/auth/confirm-email?userId={identityUser.Id}&token={Uri.EscapeDataString(emailToken)}";

        await _emailService.SendEmailConfirmationAsync(
            request.Email,
            request.Username,
            confirmationLink,
            cancellationToken);

        // Generate tokens
        var accessToken = await GenerateAccessTokenAsync(appUser, identityUser);
        var refreshToken = GenerateRefreshToken();

        identityUser.RefreshToken = refreshToken;
        identityUser.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
        await _userManager.UpdateAsync(identityUser);

        return AuthResult.Succeeded(
            accessToken,
            refreshToken,
            DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            MapToUserDto(appUser));
    }

    public async Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var emailOrUsername = request.EmailOrUsername.ToLowerInvariant();

        // Find identity user by email or username
        var identityUser = await _userManager.FindByEmailAsync(emailOrUsername)
                          ?? await _userManager.FindByNameAsync(emailOrUsername);

        if (identityUser == null || !identityUser.IsActive)
        {
            return AuthResult.Failed("Invalid credentials");
        }

        var result = await _signInManager.CheckPasswordSignInAsync(identityUser, request.Password, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            return AuthResult.Failed("Account is locked. Please try again later.");
        }

        if (!result.Succeeded)
        {
            return AuthResult.Failed("Invalid credentials");
        }

        // Get app user
        if (!identityUser.AppUserId.HasValue)
        {
            return AuthResult.Failed("User profile not found");
        }

        var appUser = await _unitOfWork.Users.GetByIdAsync(identityUser.AppUserId.Value, cancellationToken);
        if (appUser == null)
        {
            return AuthResult.Failed("User profile not found");
        }

        // Update last login
        appUser.RecordLogin();
        identityUser.LastLoginAt = DateTime.UtcNow;

        // Generate tokens
        var accessToken = await GenerateAccessTokenAsync(appUser, identityUser);
        var refreshToken = GenerateRefreshToken();

        identityUser.RefreshToken = refreshToken;
        identityUser.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);

        await _userManager.UpdateAsync(identityUser);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return AuthResult.Succeeded(
            accessToken,
            refreshToken,
            DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            MapToUserDto(appUser));
    }

    public async Task<AuthResult> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var users = _userManager.Users.Where(u => u.RefreshToken == refreshToken).ToList();
        var identityUser = users.FirstOrDefault();

        if (identityUser == null ||
            identityUser.RefreshTokenExpiryTime <= DateTime.UtcNow ||
            !identityUser.AppUserId.HasValue)
        {
            return AuthResult.Failed("Invalid refresh token");
        }

        var appUser = await _unitOfWork.Users.GetByIdAsync(identityUser.AppUserId.Value, cancellationToken);
        if (appUser == null)
        {
            return AuthResult.Failed("User not found");
        }

        var newAccessToken = await GenerateAccessTokenAsync(appUser, identityUser);
        var newRefreshToken = GenerateRefreshToken();

        identityUser.RefreshToken = newRefreshToken;
        identityUser.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);

        await _userManager.UpdateAsync(identityUser);

        return AuthResult.Succeeded(
            newAccessToken,
            newRefreshToken,
            DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            MapToUserDto(appUser));
    }

    public async Task<bool> RevokeTokenAsync(string userId, CancellationToken cancellationToken = default)
    {
        var identityUser = await _userManager.FindByIdAsync(userId);
        if (identityUser == null)
        {
            return false;
        }

        identityUser.RefreshToken = null;
        identityUser.RefreshTokenExpiryTime = null;

        await _userManager.UpdateAsync(identityUser);
        return true;
    }

    public async Task<bool> ConfirmEmailAsync(string userId, string token, CancellationToken cancellationToken = default)
    {
        var identityUser = await _userManager.FindByIdAsync(userId);
        if (identityUser == null)
        {
            return false;
        }

        var result = await _userManager.ConfirmEmailAsync(identityUser, token);
        if (!result.Succeeded)
        {
            return false;
        }

        if (identityUser.AppUserId.HasValue)
        {
            var appUser = await _unitOfWork.Users.GetByIdAsync(identityUser.AppUserId.Value, cancellationToken);
            if (appUser != null)
            {
                appUser.ConfirmEmail();
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }

        return true;
    }

    public async Task<bool> SendPasswordResetAsync(string email, CancellationToken cancellationToken = default)
    {
        var identityUser = await _userManager.FindByEmailAsync(email.ToLowerInvariant());
        if (identityUser == null)
        {
            return true; // Don't reveal if email exists
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(identityUser);
        var resetLink = $"/auth/reset-password?userId={identityUser.Id}&token={Uri.EscapeDataString(token)}";

        await _emailService.SendPasswordResetAsync(
            email,
            identityUser.UserName ?? email,
            resetLink,
            cancellationToken);

        return true;
    }

    public async Task<bool> ResetPasswordAsync(string userId, string token, string newPassword, CancellationToken cancellationToken = default)
    {
        var identityUser = await _userManager.FindByIdAsync(userId);
        if (identityUser == null)
        {
            return false;
        }

        var result = await _userManager.ResetPasswordAsync(identityUser, token, newPassword);
        if (!result.Succeeded)
        {
            return false;
        }

        // Update app user password hash
        if (identityUser.AppUserId.HasValue)
        {
            var appUser = await _unitOfWork.Users.GetByIdAsync(identityUser.AppUserId.Value, cancellationToken);
            if (appUser != null)
            {
                var newHash = _userManager.PasswordHasher.HashPassword(identityUser, newPassword);
                appUser.UpdatePassword(newHash);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }

        return true;
    }

    public async Task<bool> ChangePasswordAsync(string userId, string currentPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        var identityUser = await _userManager.FindByIdAsync(userId);
        if (identityUser == null)
        {
            return false;
        }

        var result = await _userManager.ChangePasswordAsync(identityUser, currentPassword, newPassword);
        if (!result.Succeeded)
        {
            return false;
        }

        // Update app user password hash
        if (identityUser.AppUserId.HasValue)
        {
            var appUser = await _unitOfWork.Users.GetByIdAsync(identityUser.AppUserId.Value, cancellationToken);
            if (appUser != null)
            {
                var newHash = _userManager.PasswordHasher.HashPassword(identityUser, newPassword);
                appUser.UpdatePassword(newHash);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }

        return true;
    }

    public async Task<User?> GetCurrentUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        var identityUser = await _userManager.FindByIdAsync(userId);
        if (identityUser?.AppUserId == null)
        {
            return null;
        }

        return await _unitOfWork.Users.GetByIdAsync(identityUser.AppUserId.Value, cancellationToken);
    }

    private async Task<string> GenerateAccessTokenAsync(User appUser, ApplicationUser identityUser)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, identityUser.Id.ToString()),
            new(ClaimTypes.Name, appUser.Username),
            new(ClaimTypes.Email, appUser.Email),
            new("app_user_id", appUser.Id.ToString()),
            new("is_seller", appUser.IsSeller.ToString().ToLowerInvariant()),
            new("kyc_status", appUser.KycStatus.ToString())
        };

        if (appUser.IsSeller)
        {
            claims.Add(new Claim(ClaimTypes.Role, "Seller"));
        }

        var roles = await _userManager.GetRolesAsync(identityUser);
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string GenerateRefreshToken()
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    private static UserDto MapToUserDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            EmailConfirmed = user.EmailConfirmed,
            PhoneNumberConfirmed = user.PhoneNumberConfirmed,
            IsSeller = user.IsSeller,
            AvatarUrl = user.AvatarUrl,
            KycStatus = user.KycStatus.ToString(),
            SellerRating = user.SellerRating,
            TotalSales = user.TotalSales
        };
    }
}

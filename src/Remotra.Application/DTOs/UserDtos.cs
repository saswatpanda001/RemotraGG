using Remotra.Core.Entities;

namespace Remotra.Application.DTOs;

public record UserProfileDto
{
    public Guid Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string? Email { get; init; }
    public string? PhoneNumber { get; init; }
    public string? AvatarUrl { get; init; }
    public string? Bio { get; init; }
    public bool IsSeller { get; init; }
    public bool EmailConfirmed { get; init; }
    public bool PhoneNumberConfirmed { get; init; }
    public string KycStatus { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? LastSeenAt { get; init; }
}

public record SellerProfileDto
{
    public Guid Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string? AvatarUrl { get; init; }
    public string? Bio { get; init; }
    public decimal Rating { get; init; }
    public int TotalReviews { get; init; }
    public int TotalSales { get; init; }
    public int TotalListings { get; init; }
    public bool IsOnline { get; init; }
    public DateTime? LastSeenAt { get; init; }
    public DateTime JoinedAt { get; init; }
    public bool IsKycVerified { get; init; }
}

public record UpdateProfileRequest
{
    public string? Username { get; init; }
    public string? Bio { get; init; }
    public string? AvatarUrl { get; init; }
    public string? PhoneNumber { get; init; }
}

public record BecomeSellerRequest
{
    // Currently no additional info required to become seller
}

public record KycDocumentDto
{
    public Guid Id { get; init; }
    public string Type { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string FileUrl { get; init; } = string.Empty;
    public string? RejectionReason { get; init; }
    public DateTime SubmittedAt { get; init; }
    public DateTime? ReviewedAt { get; init; }
}

public record SubmitKycRequest
{
    public KycDocumentType DocumentType { get; init; }
    public string FileUrl { get; init; } = string.Empty;
    public string? DocumentNumber { get; init; }
    public string FullName { get; init; } = string.Empty;
    public DateTime? DateOfBirth { get; init; }
}

public record UserStatsDto
{
    public decimal AvailableBalance { get; init; }
    public decimal PendingBalance { get; init; }
    public int TotalOrders { get; init; }
    public int PendingOrders { get; init; }
    public int TotalListings { get; init; }
    public int ActiveListings { get; init; }
    public int UnreadMessages { get; init; }
    public int OpenDisputes { get; init; }
}

public record UserNotificationSettingsDto
{
    public bool EmailNotifications { get; init; }
    public bool PushNotifications { get; init; }
    public bool OrderUpdates { get; init; }
    public bool MessageAlerts { get; init; }
    public bool PromotionalEmails { get; init; }
}

public record UpdateNotificationSettingsRequest
{
    public bool? EmailNotifications { get; init; }
    public bool? PushNotifications { get; init; }
    public bool? OrderUpdates { get; init; }
    public bool? MessageAlerts { get; init; }
    public bool? PromotionalEmails { get; init; }
}

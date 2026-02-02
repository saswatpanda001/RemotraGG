using Remotra.Core.Enums;

namespace Remotra.Application.DTOs;

public record DisputeDto
{
    public Guid Id { get; init; }
    public string Status { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string? Resolution { get; init; }
    public string? ResolutionNotes { get; init; }
    public DateTime? ResolvedAt { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }

    public DisputeOrderDto Order { get; init; } = null!;
    public DisputeUserDto OpenedBy { get; init; } = null!;
    public DisputeUserDto? ResolvedBy { get; init; }
    public List<DisputeEvidenceDto> Evidence { get; init; } = new();
    public List<DisputeMessageDto> Messages { get; init; } = new();
}

public record DisputeSummaryDto
{
    public Guid Id { get; init; }
    public string Status { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public string OrderNumber { get; init; } = string.Empty;
    public decimal OrderAmount { get; init; }
    public string OtherPartyUsername { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}

public record DisputeOrderDto
{
    public Guid Id { get; init; }
    public string OrderNumber { get; init; } = string.Empty;
    public string ListingTitle { get; init; } = string.Empty;
    public decimal TotalAmount { get; init; }
    public string Currency { get; init; } = "IDR";
    public DisputeUserDto Buyer { get; init; } = null!;
    public DisputeUserDto Seller { get; init; } = null!;
}

public record DisputeUserDto
{
    public Guid Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string? AvatarUrl { get; init; }
}

public record DisputeEvidenceDto
{
    public Guid Id { get; init; }
    public string Type { get; init; } = string.Empty;
    public string FileUrl { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string UploadedByUsername { get; init; } = string.Empty;
    public DateTime UploadedAt { get; init; }
}

public record DisputeMessageDto
{
    public Guid Id { get; init; }
    public string Content { get; init; } = string.Empty;
    public bool IsFromAdmin { get; init; }
    public string SenderUsername { get; init; } = string.Empty;
    public DateTime SentAt { get; init; }
}

public record OpenDisputeRequest
{
    public Guid OrderId { get; init; }
    public DisputeReason Reason { get; init; }
    public string Description { get; init; } = string.Empty;
}

public record AddDisputeEvidenceRequest
{
    public string FileUrl { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public string? Description { get; init; }
}

public record AddDisputeMessageRequest
{
    public string Content { get; init; } = string.Empty;
}

public record ResolveDisputeRequest
{
    public DisputeResolution Resolution { get; init; }
    public string Notes { get; init; } = string.Empty;
}

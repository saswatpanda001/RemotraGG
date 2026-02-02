using Remotra.Core.Enums;

namespace Remotra.Application.DTOs;

public record ConversationDto
{
    public Guid Id { get; init; }
    public Guid? OrderId { get; init; }
    public string? OrderNumber { get; init; }
    public ParticipantDto OtherParticipant { get; init; } = null!;
    public MessageSummaryDto? LastMessage { get; init; }
    public int UnreadCount { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

public record ConversationDetailDto
{
    public Guid Id { get; init; }
    public Guid? OrderId { get; init; }
    public string? OrderNumber { get; init; }
    public ParticipantDto OtherParticipant { get; init; } = null!;
    public List<MessageDto> Messages { get; init; } = new();
    public DateTime CreatedAt { get; init; }
}

public record ParticipantDto
{
    public Guid Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string? AvatarUrl { get; init; }
    public bool IsOnline { get; init; }
    public DateTime? LastSeenAt { get; init; }
}

public record MessageDto
{
    public Guid Id { get; init; }
    public Guid SenderId { get; init; }
    public string SenderUsername { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public string Type { get; init; } = "Text";
    public string? AttachmentUrl { get; init; }
    public bool IsRead { get; init; }
    public DateTime CreatedAt { get; init; }
}

public record MessageSummaryDto
{
    public string Content { get; init; } = string.Empty;
    public string SenderUsername { get; init; } = string.Empty;
    public bool IsFromMe { get; init; }
    public DateTime SentAt { get; init; }
}

public record SendMessageRequest
{
    public Guid ConversationId { get; init; }
    public string Content { get; init; } = string.Empty;
    public MessageType Type { get; init; } = MessageType.Text;
    public string? AttachmentUrl { get; init; }
}

public record StartConversationRequest
{
    public Guid RecipientId { get; init; }
    public Guid? OrderId { get; init; }
    public string? InitialMessage { get; init; }
}

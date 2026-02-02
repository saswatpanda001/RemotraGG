using Remotra.Application.Common;
using Remotra.Application.DTOs;
using Remotra.Core.Entities;
using Remotra.Core.Interfaces;

namespace Remotra.Application.Services.Implementations;

public class MessageService : IMessageService
{
    private readonly IUnitOfWork _unitOfWork;

    public MessageService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<IReadOnlyList<ConversationDto>>> GetConversationsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var conversations = await _unitOfWork.Conversations.GetUserConversationsAsync(userId, 0, 50, cancellationToken);

        var result = new List<ConversationDto>();
        foreach (var conv in conversations)
        {
            var otherParticipantId = conv.Participant1Id == userId ? conv.Participant2Id : conv.Participant1Id;
            var otherParticipant = await _unitOfWork.Users.GetByIdAsync(otherParticipantId, cancellationToken);

            var unreadCount = conv.GetUnreadCount(userId);
            var lastMessage = conv.Messages.OrderByDescending(m => m.CreatedAt).FirstOrDefault();

            result.Add(new ConversationDto
            {
                Id = conv.Id,
                OrderId = conv.OrderId,
                OrderNumber = conv.Order?.OrderNumber,
                OtherParticipant = new ParticipantDto
                {
                    Id = otherParticipant!.Id,
                    Username = otherParticipant.Username,
                    AvatarUrl = otherParticipant.AvatarUrl,
                    IsOnline = IsUserOnline(otherParticipant),
                    LastSeenAt = otherParticipant.LastLoginAt
                },
                LastMessage = lastMessage != null ? new MessageSummaryDto
                {
                    Content = lastMessage.Content,
                    SenderUsername = lastMessage.Sender.Username,
                    IsFromMe = lastMessage.SenderId == userId,
                    SentAt = lastMessage.CreatedAt
                } : null,
                UnreadCount = unreadCount,
                CreatedAt = conv.CreatedAt,
                UpdatedAt = conv.UpdatedAt
            });
        }

        return ServiceResult<IReadOnlyList<ConversationDto>>.Ok(result);
    }

    public async Task<ServiceResult<ConversationDetailDto>> GetConversationAsync(Guid userId, Guid conversationId, CancellationToken cancellationToken = default)
    {
        var conversation = await _unitOfWork.Conversations.GetWithMessagesAsync(conversationId, 100, cancellationToken);
        if (conversation == null)
        {
            return ServiceResult<ConversationDetailDto>.Fail("Conversation not found");
        }

        if (conversation.Participant1Id != userId && conversation.Participant2Id != userId)
        {
            return ServiceResult<ConversationDetailDto>.Fail("You don't have access to this conversation");
        }

        var otherParticipantId = conversation.Participant1Id == userId ? conversation.Participant2Id : conversation.Participant1Id;
        var otherParticipant = await _unitOfWork.Users.GetByIdAsync(otherParticipantId, cancellationToken);

        var messages = conversation.Messages
            .OrderBy(m => m.CreatedAt)
            .Select(m => new MessageDto
            {
                Id = m.Id,
                SenderId = m.SenderId,
                SenderUsername = m.IsSystemMessage ? "System" : m.Sender.Username,
                Content = m.Content,
                Type = m.IsSystemMessage ? "System" : "Text",
                AttachmentUrl = m.AttachmentUrl,
                IsRead = m.IsRead,
                CreatedAt = m.CreatedAt
            })
            .ToList();

        return ServiceResult<ConversationDetailDto>.Ok(new ConversationDetailDto
        {
            Id = conversation.Id,
            OrderId = conversation.OrderId,
            OrderNumber = conversation.Order?.OrderNumber,
            OtherParticipant = new ParticipantDto
            {
                Id = otherParticipant!.Id,
                Username = otherParticipant.Username,
                AvatarUrl = otherParticipant.AvatarUrl,
                IsOnline = IsUserOnline(otherParticipant),
                LastSeenAt = otherParticipant.LastLoginAt
            },
            Messages = messages,
            CreatedAt = conversation.CreatedAt
        });
    }

    public async Task<ServiceResult<ConversationDto>> StartConversationAsync(Guid userId, StartConversationRequest request, CancellationToken cancellationToken = default)
    {
        if (request.RecipientId == userId)
        {
            return ServiceResult<ConversationDto>.Fail("You cannot start a conversation with yourself");
        }

        var recipient = await _unitOfWork.Users.GetByIdAsync(request.RecipientId, cancellationToken);
        if (recipient == null)
        {
            return ServiceResult<ConversationDto>.Fail("Recipient not found");
        }

        var existingConversation = request.OrderId.HasValue
            ? await _unitOfWork.Conversations.GetByOrderAsync(request.OrderId.Value, cancellationToken)
            : await _unitOfWork.Conversations.GetByParticipantsAsync(userId, request.RecipientId, cancellationToken);

        if (existingConversation != null)
        {
            return ServiceResult<ConversationDto>.Ok(new ConversationDto
            {
                Id = existingConversation.Id,
                OrderId = existingConversation.OrderId,
                OtherParticipant = new ParticipantDto
                {
                    Id = recipient.Id,
                    Username = recipient.Username,
                    AvatarUrl = recipient.AvatarUrl,
                    IsOnline = IsUserOnline(recipient),
                    LastSeenAt = recipient.LastLoginAt
                },
                UnreadCount = existingConversation.GetUnreadCount(userId),
                CreatedAt = existingConversation.CreatedAt
            });
        }

        var conversation = Conversation.Create(userId, request.RecipientId, request.OrderId);
        await _unitOfWork.Conversations.AddAsync(conversation, cancellationToken);

        Message? initialMessage = null;
        if (request.InitialMessage != null)
        {
            initialMessage = Message.Create(userId, request.RecipientId, request.InitialMessage, conversation.Id, request.OrderId);
            conversation.UpdateLastMessage();
            conversation.IncrementUnread(request.RecipientId);
            await _unitOfWork.Messages.AddAsync(initialMessage, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);

        return ServiceResult<ConversationDto>.Ok(new ConversationDto
        {
            Id = conversation.Id,
            OrderId = conversation.OrderId,
            OtherParticipant = new ParticipantDto
            {
                Id = recipient.Id,
                Username = recipient.Username,
                AvatarUrl = recipient.AvatarUrl,
                IsOnline = IsUserOnline(recipient),
                LastSeenAt = recipient.LastLoginAt
            },
            LastMessage = initialMessage != null ? new MessageSummaryDto
            {
                Content = request.InitialMessage!,
                SenderUsername = user!.Username,
                IsFromMe = true,
                SentAt = DateTime.UtcNow
            } : null,
            UnreadCount = 0,
            CreatedAt = conversation.CreatedAt
        });
    }

    public async Task<ServiceResult<MessageDto>> SendMessageAsync(Guid userId, SendMessageRequest request, CancellationToken cancellationToken = default)
    {
        var conversation = await _unitOfWork.Conversations.GetByIdAsync(request.ConversationId, cancellationToken);
        if (conversation == null)
        {
            return ServiceResult<MessageDto>.Fail("Conversation not found");
        }

        if (conversation.Participant1Id != userId && conversation.Participant2Id != userId)
        {
            return ServiceResult<MessageDto>.Fail("You don't have access to this conversation");
        }

        var recipientId = conversation.Participant1Id == userId ? conversation.Participant2Id : conversation.Participant1Id;

        var message = Message.Create(
            userId,
            recipientId,
            request.Content,
            request.ConversationId,
            conversation.OrderId);

        if (request.AttachmentUrl != null)
        {
            var attachmentType = request.Type.ToString();
            message.SetAttachment(request.AttachmentUrl, attachmentType);
        }

        conversation.UpdateLastMessage();
        conversation.IncrementUnread(recipientId);

        await _unitOfWork.Messages.AddAsync(message, cancellationToken);
        _unitOfWork.Conversations.Update(conversation);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var sender = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);

        return ServiceResult<MessageDto>.Ok(new MessageDto
        {
            Id = message.Id,
            SenderId = message.SenderId,
            SenderUsername = sender!.Username,
            Content = message.Content,
            Type = message.IsSystemMessage ? "System" : "Text",
            AttachmentUrl = message.AttachmentUrl,
            IsRead = message.IsRead,
            CreatedAt = message.CreatedAt
        });
    }

    public async Task<ServiceResult> MarkAsReadAsync(Guid userId, Guid conversationId, CancellationToken cancellationToken = default)
    {
        var conversation = await _unitOfWork.Conversations.GetByIdAsync(conversationId, cancellationToken);
        if (conversation == null)
        {
            return ServiceResult.Fail("Conversation not found");
        }

        if (conversation.Participant1Id != userId && conversation.Participant2Id != userId)
        {
            return ServiceResult.Fail("You don't have access to this conversation");
        }

        var unreadMessages = await _unitOfWork.Messages.FindAsync(
            m => m.ConversationId == conversationId && m.RecipientId == userId && !m.IsRead,
            cancellationToken);

        foreach (var message in unreadMessages)
        {
            message.MarkAsRead();
            _unitOfWork.Messages.Update(message);
        }

        conversation.ClearUnread(userId);
        _unitOfWork.Conversations.Update(conversation);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<int>> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var count = await _unitOfWork.Messages.GetUnreadMessageCountAsync(userId, cancellationToken);
        return ServiceResult<int>.Ok(count);
    }

    private static bool IsUserOnline(User user)
    {
        return user.LastLoginAt.HasValue &&
               DateTime.UtcNow - user.LastLoginAt.Value < TimeSpan.FromMinutes(5);
    }
}

using Remotra.Application.Common;
using Remotra.Application.DTOs;

namespace Remotra.Application.Services;

public interface IMessageService
{
    Task<ServiceResult<IReadOnlyList<ConversationDto>>> GetConversationsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<ConversationDetailDto>> GetConversationAsync(Guid userId, Guid conversationId, CancellationToken cancellationToken = default);
    Task<ServiceResult<ConversationDto>> StartConversationAsync(Guid userId, StartConversationRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<MessageDto>> SendMessageAsync(Guid userId, SendMessageRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult> MarkAsReadAsync(Guid userId, Guid conversationId, CancellationToken cancellationToken = default);
    Task<ServiceResult<int>> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default);
}

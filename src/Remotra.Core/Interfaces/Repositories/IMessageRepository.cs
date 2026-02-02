using Remotra.Core.Entities;

namespace Remotra.Core.Interfaces.Repositories;

public interface IMessageRepository : IRepository<Message>
{
    Task<IReadOnlyList<Message>> GetConversationMessagesAsync(Guid conversationId, int skip, int take, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Message>> GetUnreadMessagesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<int> GetUnreadMessageCountAsync(Guid userId, CancellationToken cancellationToken = default);
    Task MarkConversationAsReadAsync(Guid conversationId, Guid userId, CancellationToken cancellationToken = default);
}

public interface IConversationRepository : IRepository<Conversation>
{
    Task<Conversation?> GetByParticipantsAsync(Guid participant1Id, Guid participant2Id, CancellationToken cancellationToken = default);
    Task<Conversation?> GetByOrderAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<Conversation?> GetByListingInquiryAsync(Guid listingId, Guid participant1Id, Guid participant2Id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Conversation>> GetUserConversationsAsync(Guid userId, int skip, int take, CancellationToken cancellationToken = default);
    Task<Conversation?> GetWithMessagesAsync(Guid id, int messageCount, CancellationToken cancellationToken = default);
}

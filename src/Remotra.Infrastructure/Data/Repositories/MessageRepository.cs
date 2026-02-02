using Microsoft.EntityFrameworkCore;
using Remotra.Core.Entities;
using Remotra.Core.Interfaces.Repositories;

namespace Remotra.Infrastructure.Data.Repositories;

public class MessageRepository : BaseRepository<Message>, IMessageRepository
{
    public MessageRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Message>> GetConversationMessagesAsync(Guid conversationId, int skip, int take, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(m => m.ConversationId == conversationId)
            .Include(m => m.Sender)
            .OrderByDescending(m => m.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Message>> GetUnreadMessagesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(m => m.RecipientId == userId && !m.IsRead)
            .Include(m => m.Sender)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetUnreadMessageCountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(m => m.RecipientId == userId && !m.IsRead, cancellationToken);
    }

    public async Task MarkConversationAsReadAsync(Guid conversationId, Guid userId, CancellationToken cancellationToken = default)
    {
        var unreadMessages = await _dbSet
            .Where(m => m.ConversationId == conversationId && m.RecipientId == userId && !m.IsRead)
            .ToListAsync(cancellationToken);

        foreach (var message in unreadMessages)
        {
            message.MarkAsRead();
        }
    }
}

public class ConversationRepository : BaseRepository<Conversation>, IConversationRepository
{
    public ConversationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Conversation?> GetByParticipantsAsync(Guid participant1Id, Guid participant2Id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(c =>
            (c.Participant1Id == participant1Id && c.Participant2Id == participant2Id) ||
            (c.Participant1Id == participant2Id && c.Participant2Id == participant1Id),
            cancellationToken);
    }

    public async Task<Conversation?> GetByOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(c => c.OrderId == orderId, cancellationToken);
    }

    public async Task<Conversation?> GetByListingInquiryAsync(Guid listingId, Guid participant1Id, Guid participant2Id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(c =>
            c.ListingId == listingId &&
            ((c.Participant1Id == participant1Id && c.Participant2Id == participant2Id) ||
             (c.Participant1Id == participant2Id && c.Participant2Id == participant1Id)),
            cancellationToken);
    }

    public async Task<IReadOnlyList<Conversation>> GetUserConversationsAsync(Guid userId, int skip, int take, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.Participant1Id == userId || c.Participant2Id == userId)
            .Include(c => c.Participant1)
            .Include(c => c.Participant2)
            .Include(c => c.Order)
            .Include(c => c.Listing)
            .OrderByDescending(c => c.LastMessageAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<Conversation?> GetWithMessagesAsync(Guid id, int messageCount, CancellationToken cancellationToken = default)
    {
        var conversation = await _dbSet
            .Include(c => c.Participant1)
            .Include(c => c.Participant2)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (conversation != null)
        {
            await _context.Messages
                .Where(m => m.ConversationId == id)
                .OrderByDescending(m => m.CreatedAt)
                .Take(messageCount)
                .LoadAsync(cancellationToken);
        }

        return conversation;
    }
}

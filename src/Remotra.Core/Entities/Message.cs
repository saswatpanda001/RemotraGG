using Remotra.Core.Common;

namespace Remotra.Core.Entities;

public class Message : BaseEntity
{
    public string Content { get; private set; } = string.Empty;
    public bool IsRead { get; private set; }
    public DateTime? ReadAt { get; private set; }
    public bool IsSystemMessage { get; private set; }
    public string? AttachmentUrl { get; private set; }
    public string? AttachmentType { get; private set; }

    // Relationships
    public Guid SenderId { get; private set; }
    public User Sender { get; private set; } = null!;

    public Guid RecipientId { get; private set; }
    public User Recipient { get; private set; } = null!;

    // Optional: linked to an order
    public Guid? OrderId { get; private set; }
    public Order? Order { get; private set; }

    // Optional: linked to a listing (pre-purchase inquiry)
    public Guid? ListingId { get; private set; }
    public Listing? Listing { get; private set; }

    // Conversation thread
    public Guid ConversationId { get; private set; }

    private Message() { }

    public static Message Create(
        Guid senderId,
        Guid recipientId,
        string content,
        Guid conversationId,
        Guid? orderId = null,
        Guid? listingId = null)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Content is required", nameof(content));
        if (senderId == recipientId)
            throw new ArgumentException("Cannot send message to yourself");

        return new Message
        {
            SenderId = senderId,
            RecipientId = recipientId,
            Content = content,
            ConversationId = conversationId,
            OrderId = orderId,
            ListingId = listingId,
            IsSystemMessage = false
        };
    }

    public static Message CreateSystemMessage(
        Guid recipientId,
        string content,
        Guid conversationId,
        Guid? orderId = null)
    {
        return new Message
        {
            SenderId = Guid.Empty,
            RecipientId = recipientId,
            Content = content,
            ConversationId = conversationId,
            OrderId = orderId,
            IsSystemMessage = true
        };
    }

    public void MarkAsRead()
    {
        if (!IsRead)
        {
            IsRead = true;
            ReadAt = DateTime.UtcNow;
            SetUpdated();
        }
    }

    public void SetAttachment(string url, string type)
    {
        AttachmentUrl = url;
        AttachmentType = type;
        SetUpdated();
    }
}

public class Conversation : BaseEntity
{
    public Guid Participant1Id { get; private set; }
    public User Participant1 { get; private set; } = null!;

    public Guid Participant2Id { get; private set; }
    public User Participant2 { get; private set; } = null!;

    public Guid? OrderId { get; private set; }
    public Order? Order { get; private set; }

    public Guid? ListingId { get; private set; }
    public Listing? Listing { get; private set; }

    public DateTime? LastMessageAt { get; private set; }
    public int UnreadCount1 { get; private set; }
    public int UnreadCount2 { get; private set; }

    private readonly List<Message> _messages = [];
    public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();

    private Conversation() { }

    public static Conversation Create(Guid participant1Id, Guid participant2Id, Guid? orderId = null, Guid? listingId = null)
    {
        return new Conversation
        {
            Participant1Id = participant1Id,
            Participant2Id = participant2Id,
            OrderId = orderId,
            ListingId = listingId
        };
    }

    public void UpdateLastMessage()
    {
        LastMessageAt = DateTime.UtcNow;
        SetUpdated();
    }

    public void IncrementUnread(Guid recipientId)
    {
        if (recipientId == Participant1Id)
            UnreadCount1++;
        else if (recipientId == Participant2Id)
            UnreadCount2++;

        SetUpdated();
    }

    public void ClearUnread(Guid userId)
    {
        if (userId == Participant1Id)
            UnreadCount1 = 0;
        else if (userId == Participant2Id)
            UnreadCount2 = 0;

        SetUpdated();
    }

    public int GetUnreadCount(Guid userId)
    {
        if (userId == Participant1Id) return UnreadCount1;
        if (userId == Participant2Id) return UnreadCount2;
        return 0;
    }
}

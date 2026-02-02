using Remotra.Core.Common;
using Remotra.Core.Enums;

namespace Remotra.Core.Entities;

public class Dispute : BaseEntity
{
    public DisputeReason Reason { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public DisputeStatus Status { get; private set; } = DisputeStatus.Open;
    public string? Resolution { get; private set; }
    public DateTime? ResolvedAt { get; private set; }
    public Guid? ResolvedByAdminId { get; private set; }
    public User? ResolvedByAdmin { get; private set; }

    // Deadline for resolution
    public DateTime DeadlineAt { get; private set; }

    // Relationships
    public Guid OrderId { get; private set; }
    public Order Order { get; private set; } = null!;

    public Guid OpenedById { get; private set; }
    public User OpenedBy { get; private set; } = null!;

    public Guid BuyerId { get; private set; }
    public User Buyer { get; private set; } = null!;

    public Guid SellerId { get; private set; }
    public User Seller { get; private set; } = null!;

    // Evidence
    private readonly List<DisputeEvidence> _evidence = [];
    public IReadOnlyCollection<DisputeEvidence> Evidence => _evidence.AsReadOnly();

    // Messages during dispute
    private readonly List<DisputeMessage> _messages = [];
    public IReadOnlyCollection<DisputeMessage> DisputeMessages => _messages.AsReadOnly();

    private Dispute() { }

    public static Dispute Create(
        Order order,
        Guid openedById,
        DisputeReason reason,
        string description,
        int deadlineHours = 72)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required", nameof(description));

        if (!order.CanBeDisputed())
            throw new InvalidOperationException("This order cannot be disputed");

        return new Dispute
        {
            OrderId = order.Id,
            OpenedById = openedById,
            BuyerId = order.BuyerId,
            SellerId = order.SellerId,
            Reason = reason,
            Description = description,
            DeadlineAt = DateTime.UtcNow.AddHours(deadlineHours)
        };
    }

    public void StartReview()
    {
        if (Status != DisputeStatus.Open)
            throw new InvalidOperationException("Dispute is not open");

        Status = DisputeStatus.UnderReview;
        SetUpdated();
    }

    public void ResolveInBuyerFavor(Guid adminId, string resolution)
    {
        ResolveDispute(adminId, resolution, DisputeStatus.ResolvedBuyerFavor);
    }

    public void ResolveInSellerFavor(Guid adminId, string resolution)
    {
        ResolveDispute(adminId, resolution, DisputeStatus.ResolvedSellerFavor);
    }

    private void ResolveDispute(Guid adminId, string resolution, DisputeStatus status)
    {
        if (Status != DisputeStatus.UnderReview && Status != DisputeStatus.Open)
            throw new InvalidOperationException("Dispute must be open or under review to resolve");

        if (string.IsNullOrWhiteSpace(resolution))
            throw new ArgumentException("Resolution is required", nameof(resolution));

        Status = status;
        Resolution = resolution;
        ResolvedAt = DateTime.UtcNow;
        ResolvedByAdminId = adminId;
        SetUpdated();
    }

    public void Close(string resolution)
    {
        if (Status == DisputeStatus.Closed)
            throw new InvalidOperationException("Dispute is already closed");

        Status = DisputeStatus.Closed;
        Resolution = resolution;
        ResolvedAt = DateTime.UtcNow;
        SetUpdated();
    }

    public void AddEvidence(Guid userId, string fileUrl, string fileType, string? description = null)
    {
        if (Status != DisputeStatus.Open && Status != DisputeStatus.UnderReview)
            throw new InvalidOperationException("Cannot add evidence to resolved dispute");

        var evidence = DisputeEvidence.Create(Id, userId, fileUrl, fileType, description);
        _evidence.Add(evidence);
        SetUpdated();
    }

    public void AddMessage(Guid senderId, string content, bool isAdmin = false)
    {
        if (Status != DisputeStatus.Open && Status != DisputeStatus.UnderReview)
            throw new InvalidOperationException("Cannot add messages to resolved dispute");

        var message = DisputeMessage.Create(Id, senderId, content, isAdmin);
        _messages.Add(message);
        SetUpdated();
    }

    public bool IsOpen() => Status == DisputeStatus.Open || Status == DisputeStatus.UnderReview;
    public bool IsResolved() => Status == DisputeStatus.ResolvedBuyerFavor || Status == DisputeStatus.ResolvedSellerFavor || Status == DisputeStatus.Closed;
    public bool IsExpired() => DateTime.UtcNow > DeadlineAt && IsOpen();
    public bool ResolvedForBuyer() => Status == DisputeStatus.ResolvedBuyerFavor;
    public bool ResolvedForSeller() => Status == DisputeStatus.ResolvedSellerFavor;
}

public class DisputeEvidence : BaseEntity
{
    public Guid DisputeId { get; private set; }
    public Guid UploadedById { get; private set; }
    public User UploadedBy { get; private set; } = null!;
    public string FileUrl { get; private set; } = string.Empty;
    public string FileType { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    private DisputeEvidence() { }

    public static DisputeEvidence Create(Guid disputeId, Guid uploadedById, string fileUrl, string fileType, string? description)
    {
        return new DisputeEvidence
        {
            DisputeId = disputeId,
            UploadedById = uploadedById,
            FileUrl = fileUrl,
            FileType = fileType,
            Description = description
        };
    }
}

public class DisputeMessage : BaseEntity
{
    public Guid DisputeId { get; private set; }
    public Guid SenderId { get; private set; }
    public User Sender { get; private set; } = null!;
    public string Content { get; private set; } = string.Empty;
    public bool IsAdminMessage { get; private set; }

    private DisputeMessage() { }

    public static DisputeMessage Create(Guid disputeId, Guid senderId, string content, bool isAdmin = false)
    {
        return new DisputeMessage
        {
            DisputeId = disputeId,
            SenderId = senderId,
            Content = content,
            IsAdminMessage = isAdmin
        };
    }
}

using Remotra.Core.Common;
using Remotra.Core.Enums;
using Remotra.Core.ValueObjects;

namespace Remotra.Core.Entities;

public class Escrow : BaseEntity
{
    public Money Amount { get; private set; } = null!;
    public Money TransactionFee { get; private set; } = null!;
    public Money SellerAmount { get; private set; } = null!;
    public EscrowStatus Status { get; private set; } = EscrowStatus.Pending;
    public DateTime? HeldAt { get; private set; }
    public DateTime? ReleasedAt { get; private set; }
    public DateTime? RefundedAt { get; private set; }
    public string? ReleaseNotes { get; private set; }

    // Relationships
    public Guid OrderId { get; private set; }
    public Order Order { get; private set; } = null!;

    public Guid BuyerId { get; private set; }
    public User Buyer { get; private set; } = null!;

    public Guid SellerId { get; private set; }
    public User Seller { get; private set; } = null!;

    // Transaction tracking
    private readonly List<EscrowTransaction> _transactions = [];
    public IReadOnlyCollection<EscrowTransaction> Transactions => _transactions.AsReadOnly();

    private Escrow() { }

    public static Escrow Create(Order order)
    {
        if (order.PaymentStatus != PaymentStatus.Completed)
            throw new InvalidOperationException("Cannot create escrow for unpaid order");

        return new Escrow
        {
            Amount = order.Amount,
            TransactionFee = order.TransactionFee,
            SellerAmount = order.SellerEarnings,
            OrderId = order.Id,
            BuyerId = order.BuyerId,
            SellerId = order.SellerId,
            Status = EscrowStatus.Pending
        };
    }

    public void Hold()
    {
        if (Status != EscrowStatus.Pending)
            throw new InvalidOperationException("Escrow is not in pending status");

        Status = EscrowStatus.Held;
        HeldAt = DateTime.UtcNow;
        AddTransaction(EscrowTransactionType.Hold, Amount, "Funds held in escrow");
        SetUpdated();
    }

    public void Release(string? notes = null)
    {
        if (Status != EscrowStatus.Held)
            throw new InvalidOperationException("Escrow must be held before releasing");

        Status = EscrowStatus.Released;
        ReleasedAt = DateTime.UtcNow;
        ReleaseNotes = notes;
        AddTransaction(EscrowTransactionType.Release, SellerAmount, "Funds released to seller");
        SetUpdated();
    }

    public void Refund(string? notes = null)
    {
        if (Status != EscrowStatus.Held && Status != EscrowStatus.Disputed)
            throw new InvalidOperationException("Escrow must be held or disputed before refunding");

        Status = EscrowStatus.Refunded;
        RefundedAt = DateTime.UtcNow;
        ReleaseNotes = notes;
        AddTransaction(EscrowTransactionType.Refund, Amount, "Funds refunded to buyer");
        SetUpdated();
    }

    public void MarkDisputed()
    {
        if (Status != EscrowStatus.Held)
            throw new InvalidOperationException("Escrow must be held before marking as disputed");

        Status = EscrowStatus.Disputed;
        AddTransaction(EscrowTransactionType.Dispute, Amount, "Escrow marked as disputed");
        SetUpdated();
    }

    public void ResolveDispute(bool inBuyerFavor, string notes)
    {
        if (Status != EscrowStatus.Disputed)
            throw new InvalidOperationException("Escrow must be disputed to resolve");

        if (inBuyerFavor)
        {
            Refund(notes);
        }
        else
        {
            Release(notes);
        }
    }

    private void AddTransaction(EscrowTransactionType type, Money amount, string description)
    {
        var transaction = EscrowTransaction.Create(Id, type, amount, description);
        _transactions.Add(transaction);
    }

    public bool IsHeld() => Status == EscrowStatus.Held;
    public bool IsReleased() => Status == EscrowStatus.Released;
    public bool IsRefunded() => Status == EscrowStatus.Refunded;
    public bool IsDisputed() => Status == EscrowStatus.Disputed;
}

public enum EscrowTransactionType
{
    Hold = 0,
    Release = 1,
    Refund = 2,
    Dispute = 3
}

public class EscrowTransaction : BaseEntity
{
    public Guid EscrowId { get; private set; }
    public EscrowTransactionType Type { get; private set; }
    public Money Amount { get; private set; } = null!;
    public string Description { get; private set; } = string.Empty;

    private EscrowTransaction() { }

    public static EscrowTransaction Create(Guid escrowId, EscrowTransactionType type, Money amount, string description)
    {
        return new EscrowTransaction
        {
            EscrowId = escrowId,
            Type = type,
            Amount = amount,
            Description = description
        };
    }
}

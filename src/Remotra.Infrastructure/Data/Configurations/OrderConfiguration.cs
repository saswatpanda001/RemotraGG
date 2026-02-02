using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Remotra.Core.Entities;

namespace Remotra.Infrastructure.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.OrderNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(o => o.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(o => o.PaymentMethod)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(o => o.PaymentStatus)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(o => o.PaymentReference)
            .HasMaxLength(200);

        builder.Property(o => o.CancellationReason)
            .HasMaxLength(500);

        builder.Property(o => o.DeliveryData)
            .HasMaxLength(5000);

        builder.Property(o => o.BuyerNotes)
            .HasMaxLength(1000);

        // Money value objects
        builder.OwnsOne(o => o.Amount, m =>
        {
            m.Property(p => p.Amount).HasColumnName("amount").HasPrecision(18, 2).IsRequired();
            m.Property(p => p.Currency).HasColumnName("amount_currency").HasConversion<string>().HasMaxLength(10).IsRequired();
        });

        builder.OwnsOne(o => o.TransactionFee, m =>
        {
            m.Property(p => p.Amount).HasColumnName("transaction_fee").HasPrecision(18, 2).IsRequired();
            m.Property(p => p.Currency).HasColumnName("fee_currency").HasConversion<string>().HasMaxLength(10).IsRequired();
        });

        builder.OwnsOne(o => o.SellerEarnings, m =>
        {
            m.Property(p => p.Amount).HasColumnName("seller_earnings").HasPrecision(18, 2).IsRequired();
            m.Property(p => p.Currency).HasColumnName("earnings_currency").HasConversion<string>().HasMaxLength(10).IsRequired();
        });

        builder.HasOne(o => o.Listing)
            .WithMany(l => l.Orders)
            .HasForeignKey(o => o.ListingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Buyer)
            .WithMany(u => u.BuyerOrders)
            .HasForeignKey(o => o.BuyerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Seller)
            .WithMany(u => u.SellerOrders)
            .HasForeignKey(o => o.SellerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Escrow)
            .WithOne(e => e.Order)
            .HasForeignKey<Order>(o => o.EscrowId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Dispute)
            .WithOne(d => d.Order)
            .HasForeignKey<Order>(o => o.DisputeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Review)
            .WithOne(r => r.Order)
            .HasForeignKey<Order>(o => o.ReviewId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(o => o.OrderNumber).IsUnique();
        builder.HasIndex(o => o.BuyerId);
        builder.HasIndex(o => o.SellerId);
        builder.HasIndex(o => o.Status);
        builder.HasIndex(o => o.PaymentStatus);
        builder.HasIndex(o => o.AutoConfirmAt);
        builder.HasIndex(o => o.CreatedAt);
    }
}

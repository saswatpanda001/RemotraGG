using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Remotra.Core.Entities;

namespace Remotra.Infrastructure.Data.Configurations;

public class EscrowConfiguration : IEntityTypeConfiguration<Escrow>
{
    public void Configure(EntityTypeBuilder<Escrow> builder)
    {
        builder.ToTable("escrows");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(e => e.ReleaseNotes)
            .HasMaxLength(1000);

        // Money value objects
        builder.OwnsOne(e => e.Amount, m =>
        {
            m.Property(p => p.Amount).HasColumnName("amount").HasPrecision(18, 2).IsRequired();
            m.Property(p => p.Currency).HasColumnName("amount_currency").HasConversion<string>().HasMaxLength(10).IsRequired();
        });

        builder.OwnsOne(e => e.TransactionFee, m =>
        {
            m.Property(p => p.Amount).HasColumnName("transaction_fee").HasPrecision(18, 2).IsRequired();
            m.Property(p => p.Currency).HasColumnName("fee_currency").HasConversion<string>().HasMaxLength(10).IsRequired();
        });

        builder.OwnsOne(e => e.SellerAmount, m =>
        {
            m.Property(p => p.Amount).HasColumnName("seller_amount").HasPrecision(18, 2).IsRequired();
            m.Property(p => p.Currency).HasColumnName("seller_currency").HasConversion<string>().HasMaxLength(10).IsRequired();
        });

        builder.HasOne(e => e.Buyer)
            .WithMany()
            .HasForeignKey(e => e.BuyerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Seller)
            .WithMany()
            .HasForeignKey(e => e.SellerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.OrderId).IsUnique();
        builder.HasIndex(e => e.BuyerId);
        builder.HasIndex(e => e.SellerId);
        builder.HasIndex(e => e.Status);
    }
}

public class EscrowTransactionConfiguration : IEntityTypeConfiguration<EscrowTransaction>
{
    public void Configure(EntityTypeBuilder<EscrowTransaction> builder)
    {
        builder.ToTable("escrow_transactions");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Type)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(t => t.Description)
            .HasMaxLength(500);

        builder.OwnsOne(t => t.Amount, m =>
        {
            m.Property(p => p.Amount).HasColumnName("amount").HasPrecision(18, 2).IsRequired();
            m.Property(p => p.Currency).HasColumnName("currency").HasConversion<string>().HasMaxLength(10).IsRequired();
        });

        builder.HasIndex(t => t.EscrowId);
    }
}

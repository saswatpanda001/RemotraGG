using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Remotra.Core.Entities;

namespace Remotra.Infrastructure.Data.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.PaymentNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Method)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(p => p.ExternalPaymentId)
            .HasMaxLength(200);

        builder.Property(p => p.ExternalPaymentUrl)
            .HasMaxLength(500);

        builder.Property(p => p.QrCodeUrl)
            .HasMaxLength(500);

        builder.Property(p => p.VirtualAccountNumber)
            .HasMaxLength(50);

        builder.Property(p => p.BankCode)
            .HasMaxLength(20);

        builder.Property(p => p.CryptoWalletAddress)
            .HasMaxLength(100);

        builder.Property(p => p.CryptoAmount)
            .HasPrecision(18, 8);

        builder.Property(p => p.CryptoNetwork)
            .HasMaxLength(20);

        builder.Property(p => p.FailureReason)
            .HasMaxLength(500);

        builder.Property(p => p.WebhookPayload)
            .HasColumnType("jsonb");

        builder.OwnsOne(p => p.Amount, m =>
        {
            m.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18, 2).IsRequired();
            m.Property(x => x.Currency).HasColumnName("currency").HasConversion<string>().HasMaxLength(10).IsRequired();
        });

        builder.HasOne(p => p.Order)
            .WithMany()
            .HasForeignKey(p => p.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.PaymentNumber).IsUnique();
        builder.HasIndex(p => p.OrderId);
        builder.HasIndex(p => p.ExternalPaymentId);
        builder.HasIndex(p => p.Status);
        builder.HasIndex(p => p.ExpiresAt);
    }
}

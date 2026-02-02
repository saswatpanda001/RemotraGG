using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Remotra.Core.Entities;

namespace Remotra.Infrastructure.Data.Configurations;

public class WithdrawalConfiguration : IEntityTypeConfiguration<Withdrawal>
{
    public void Configure(EntityTypeBuilder<Withdrawal> builder)
    {
        builder.ToTable("withdrawals");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Method)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(w => w.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(w => w.TransactionReference)
            .HasMaxLength(200);

        builder.Property(w => w.FailureReason)
            .HasMaxLength(500);

        builder.Property(w => w.BankName)
            .HasMaxLength(100);

        builder.Property(w => w.BankAccountNumber)
            .HasMaxLength(50);

        builder.Property(w => w.BankAccountHolderName)
            .HasMaxLength(100);

        builder.Property(w => w.CryptoWalletAddress)
            .HasMaxLength(100);

        builder.Property(w => w.CryptoNetwork)
            .HasMaxLength(20);

        // Money value objects
        builder.OwnsOne(w => w.Amount, m =>
        {
            m.Property(p => p.Amount).HasColumnName("amount").HasPrecision(18, 2).IsRequired();
            m.Property(p => p.Currency).HasColumnName("amount_currency").HasConversion<string>().HasMaxLength(10).IsRequired();
        });

        builder.OwnsOne(w => w.Fee, m =>
        {
            m.Property(p => p.Amount).HasColumnName("fee").HasPrecision(18, 2).IsRequired();
            m.Property(p => p.Currency).HasColumnName("fee_currency").HasConversion<string>().HasMaxLength(10).IsRequired();
        });

        builder.OwnsOne(w => w.NetAmount, m =>
        {
            m.Property(p => p.Amount).HasColumnName("net_amount").HasPrecision(18, 2).IsRequired();
            m.Property(p => p.Currency).HasColumnName("net_currency").HasConversion<string>().HasMaxLength(10).IsRequired();
        });

        builder.HasOne(w => w.User)
            .WithMany()
            .HasForeignKey(w => w.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(w => w.UserId);
        builder.HasIndex(w => w.Status);
        builder.HasIndex(w => w.ScheduledReleaseAt);
        builder.HasIndex(w => w.CreatedAt);
    }
}

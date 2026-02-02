using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Remotra.Core.Entities;
using Remotra.Core.Enums;

namespace Remotra.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Username)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(u => u.PasswordHash)
            .IsRequired();

        builder.Property(u => u.PhoneNumber)
            .HasMaxLength(20);

        builder.Property(u => u.AvatarUrl)
            .HasMaxLength(500);

        builder.Property(u => u.PreferredLanguage)
            .HasMaxLength(10)
            .HasDefaultValue("id");

        builder.Property(u => u.PreferredCurrency)
            .HasConversion<string>()
            .HasMaxLength(10);

        builder.Property(u => u.KycStatus)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(u => u.SellerBio)
            .HasMaxLength(1000);

        builder.Property(u => u.SellerRating)
            .HasPrecision(3, 2);

        builder.Property(u => u.AvailableBalance)
            .HasPrecision(18, 2);

        builder.Property(u => u.PendingBalance)
            .HasPrecision(18, 2);

        // Bank Account (owned entity)
        builder.OwnsOne(u => u.BankAccount, ba =>
        {
            ba.Property(b => b.BankName).HasColumnName("bank_name").HasMaxLength(100);
            ba.Property(b => b.BankCode).HasColumnName("bank_code").HasMaxLength(20);
            ba.Property(b => b.AccountNumber).HasColumnName("bank_account_number").HasMaxLength(50);
            ba.Property(b => b.AccountHolderName).HasColumnName("bank_account_holder").HasMaxLength(100);
        });

        // Crypto Wallet (owned entity)
        builder.OwnsOne(u => u.CryptoWallet, cw =>
        {
            cw.Property(c => c.Network).HasColumnName("crypto_network").HasMaxLength(20);
            cw.Property(c => c.Address).HasColumnName("crypto_address").HasMaxLength(100);
        });

        builder.HasIndex(u => u.Username).IsUnique();
        builder.HasIndex(u => u.Email).IsUnique();
        builder.HasIndex(u => u.PhoneNumber);
        builder.HasIndex(u => u.IsSeller);
        builder.HasIndex(u => u.IsDeleted);

        builder.HasQueryFilter(u => !u.IsDeleted);
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Remotra.Core.Entities;
using Remotra.Core.Enums;

namespace Remotra.Infrastructure.Data.Configurations;

public class ListingConfiguration : IEntityTypeConfiguration<Listing>
{
    public void Configure(EntityTypeBuilder<Listing> builder)
    {
        builder.ToTable("listings");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(l => l.Description)
            .IsRequired()
            .HasMaxLength(5000);

        builder.Property(l => l.Type)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(l => l.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(l => l.DeliveryType)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(l => l.DeliveryDataEncrypted)
            .HasMaxLength(5000);

        builder.Property(l => l.DeliveryInstructions)
            .HasMaxLength(2000);

        // Price as owned entity
        builder.OwnsOne(l => l.Price, p =>
        {
            p.Property(m => m.Amount)
                .HasColumnName("price_amount")
                .HasPrecision(18, 2)
                .IsRequired();

            p.Property(m => m.Currency)
                .HasColumnName("price_currency")
                .HasConversion<string>()
                .HasMaxLength(10)
                .IsRequired();
        });

        // Images stored as JSON array
        builder.Property(l => l.ImageUrls)
            .HasConversion(
                v => string.Join(";", v),
                v => v.Split(";", StringSplitOptions.RemoveEmptyEntries).ToList()
            )
            .HasColumnName("image_urls")
            .HasMaxLength(2500);

        builder.HasOne(l => l.Seller)
            .WithMany(u => u.Listings)
            .HasForeignKey(l => l.SellerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Game)
            .WithMany(g => g.Listings)
            .HasForeignKey(l => l.GameId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Category)
            .WithMany(c => c.Listings)
            .HasForeignKey(l => l.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(l => l.SellerId);
        builder.HasIndex(l => l.GameId);
        builder.HasIndex(l => l.CategoryId);
        builder.HasIndex(l => l.Status);
        builder.HasIndex(l => l.Type);
        builder.HasIndex(l => l.BoostedAt);
        builder.HasIndex(l => l.CreatedAt);
        builder.HasIndex(l => l.IsDeleted);

        builder.HasQueryFilter(l => !l.IsDeleted);
    }
}

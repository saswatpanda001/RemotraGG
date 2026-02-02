using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Remotra.Core.Entities;

namespace Remotra.Infrastructure.Data.Configurations;

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("games");

        builder.HasKey(g => g.Id);

        builder.Property(g => g.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(g => g.Slug)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(g => g.Description)
            .HasMaxLength(2000);

        builder.Property(g => g.IconUrl)
            .HasMaxLength(500);

        builder.Property(g => g.BannerUrl)
            .HasMaxLength(500);

        builder.Property(g => g.Publisher)
            .HasMaxLength(200);

        builder.HasIndex(g => g.Slug).IsUnique();
        builder.HasIndex(g => g.Name);
        builder.HasIndex(g => g.IsActive);
        builder.HasIndex(g => g.SortOrder);
        builder.HasIndex(g => g.IsDeleted);

        builder.HasQueryFilter(g => !g.IsDeleted);
    }
}

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Slug)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Description)
            .HasMaxLength(500);

        builder.Property(c => c.ListingType)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.HasOne(c => c.Game)
            .WithMany(g => g.Categories)
            .HasForeignKey(c => c.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.ParentCategory)
            .WithMany(c => c.SubCategories)
            .HasForeignKey(c => c.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => new { c.GameId, c.Slug }).IsUnique();
        builder.HasIndex(c => c.IsActive);
        builder.HasIndex(c => c.SortOrder);
    }
}

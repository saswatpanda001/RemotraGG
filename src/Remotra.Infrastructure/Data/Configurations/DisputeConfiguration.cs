using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Remotra.Core.Entities;

namespace Remotra.Infrastructure.Data.Configurations;

public class DisputeConfiguration : IEntityTypeConfiguration<Dispute>
{
    public void Configure(EntityTypeBuilder<Dispute> builder)
    {
        builder.ToTable("disputes");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Reason)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(d => d.Description)
            .IsRequired()
            .HasMaxLength(5000);

        builder.Property(d => d.Status)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(d => d.Resolution)
            .HasMaxLength(2000);

        builder.HasOne(d => d.OpenedBy)
            .WithMany()
            .HasForeignKey(d => d.OpenedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.Buyer)
            .WithMany()
            .HasForeignKey(d => d.BuyerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.Seller)
            .WithMany()
            .HasForeignKey(d => d.SellerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.ResolvedByAdmin)
            .WithMany()
            .HasForeignKey(d => d.ResolvedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(d => d.OrderId).IsUnique();
        builder.HasIndex(d => d.Status);
        builder.HasIndex(d => d.DeadlineAt);
        builder.HasIndex(d => d.CreatedAt);
    }
}

public class DisputeEvidenceConfiguration : IEntityTypeConfiguration<DisputeEvidence>
{
    public void Configure(EntityTypeBuilder<DisputeEvidence> builder)
    {
        builder.ToTable("dispute_evidences");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.FileUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(e => e.FileType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.Description)
            .HasMaxLength(500);

        builder.HasOne(e => e.UploadedBy)
            .WithMany()
            .HasForeignKey(e => e.UploadedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.DisputeId);
    }
}

public class DisputeMessageConfiguration : IEntityTypeConfiguration<DisputeMessage>
{
    public void Configure(EntityTypeBuilder<DisputeMessage> builder)
    {
        builder.ToTable("dispute_messages");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Content)
            .IsRequired()
            .HasMaxLength(5000);

        builder.HasOne(m => m.Sender)
            .WithMany()
            .HasForeignKey(m => m.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => m.DisputeId);
        builder.HasIndex(m => m.CreatedAt);
    }
}

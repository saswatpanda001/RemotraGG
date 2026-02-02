using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Remotra.Core.Entities;

namespace Remotra.Infrastructure.Data.Configurations;

public class KycDocumentConfiguration : IEntityTypeConfiguration<KycDocument>
{
    public void Configure(EntityTypeBuilder<KycDocument> builder)
    {
        builder.ToTable("kyc_documents");

        builder.HasKey(k => k.Id);

        builder.Property(k => k.DocumentType)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(k => k.DocumentNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(k => k.FrontImageUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(k => k.BackImageUrl)
            .HasMaxLength(500);

        builder.Property(k => k.SelfieImageUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(k => k.FullName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(k => k.Address)
            .HasMaxLength(500);

        builder.Property(k => k.VerificationStatus)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(k => k.RejectionReason)
            .HasMaxLength(500);

        builder.Property(k => k.ExternalVerificationId)
            .HasMaxLength(200);

        builder.Property(k => k.ExternalVerificationResult)
            .HasColumnType("jsonb");

        builder.HasOne(k => k.User)
            .WithMany()
            .HasForeignKey(k => k.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(k => k.VerifiedByAdmin)
            .WithMany()
            .HasForeignKey(k => k.VerifiedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(k => k.UserId);
        builder.HasIndex(k => k.VerificationStatus);
        builder.HasIndex(k => k.CreatedAt);
    }
}

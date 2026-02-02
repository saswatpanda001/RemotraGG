using Remotra.Core.Common;
using Remotra.Core.Enums;

namespace Remotra.Core.Entities;

public class KycDocument : BaseEntity
{
    public KycDocumentType DocumentType { get; private set; }
    public string DocumentNumber { get; private set; } = string.Empty;
    public string FrontImageUrl { get; private set; } = string.Empty;
    public string? BackImageUrl { get; private set; }
    public string SelfieImageUrl { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public DateTime DateOfBirth { get; private set; }
    public string? Address { get; private set; }
    public KycVerificationStatus VerificationStatus { get; private set; } = KycVerificationStatus.Pending;
    public string? RejectionReason { get; private set; }
    public DateTime? VerifiedAt { get; private set; }
    public Guid? VerifiedByAdminId { get; private set; }
    public User? VerifiedByAdmin { get; private set; }

    // External verification provider
    public string? ExternalVerificationId { get; private set; }
    public string? ExternalVerificationResult { get; private set; }

    // Relationships
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;

    private KycDocument() { }

    public static KycDocument Create(
        Guid userId,
        KycDocumentType documentType,
        string documentNumber,
        string frontImageUrl,
        string selfieImageUrl,
        string fullName,
        DateTime dateOfBirth,
        string? backImageUrl = null,
        string? address = null)
    {
        if (string.IsNullOrWhiteSpace(documentNumber))
            throw new ArgumentException("Document number is required", nameof(documentNumber));
        if (string.IsNullOrWhiteSpace(frontImageUrl))
            throw new ArgumentException("Front image is required", nameof(frontImageUrl));
        if (string.IsNullOrWhiteSpace(selfieImageUrl))
            throw new ArgumentException("Selfie image is required", nameof(selfieImageUrl));
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name is required", nameof(fullName));
        if (dateOfBirth > DateTime.UtcNow.AddYears(-16))
            throw new ArgumentException("Must be at least 16 years old", nameof(dateOfBirth));

        return new KycDocument
        {
            UserId = userId,
            DocumentType = documentType,
            DocumentNumber = documentNumber,
            FrontImageUrl = frontImageUrl,
            BackImageUrl = backImageUrl,
            SelfieImageUrl = selfieImageUrl,
            FullName = fullName,
            DateOfBirth = dateOfBirth,
            Address = address
        };
    }

    public void StartVerification(string externalVerificationId)
    {
        if (VerificationStatus != KycVerificationStatus.Pending)
            throw new InvalidOperationException("Verification already started");

        ExternalVerificationId = externalVerificationId;
        VerificationStatus = KycVerificationStatus.Processing;
        SetUpdated();
    }

    public void Approve(Guid adminId, string? externalResult = null)
    {
        if (VerificationStatus == KycVerificationStatus.Approved)
            throw new InvalidOperationException("Already approved");

        VerificationStatus = KycVerificationStatus.Approved;
        VerifiedAt = DateTime.UtcNow;
        VerifiedByAdminId = adminId;
        ExternalVerificationResult = externalResult;
        SetUpdated();
    }

    public void Reject(Guid adminId, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Rejection reason is required", nameof(reason));

        VerificationStatus = KycVerificationStatus.Rejected;
        RejectionReason = reason;
        VerifiedAt = DateTime.UtcNow;
        VerifiedByAdminId = adminId;
        SetUpdated();
    }

    public void RequestResubmission(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Reason is required", nameof(reason));

        VerificationStatus = KycVerificationStatus.ResubmissionRequired;
        RejectionReason = reason;
        SetUpdated();
    }

    public bool IsVerified() => VerificationStatus == KycVerificationStatus.Approved;
    public bool IsPending() => VerificationStatus == KycVerificationStatus.Pending || VerificationStatus == KycVerificationStatus.Processing;
    public bool IsRejected() => VerificationStatus == KycVerificationStatus.Rejected;

    public string GetMaskedDocumentNumber()
    {
        if (DocumentNumber.Length <= 4)
            return DocumentNumber;

        return new string('*', DocumentNumber.Length - 4) + DocumentNumber[^4..];
    }
}

public enum KycDocumentType
{
    NationalId = 0,     // KTP for Indonesia
    Passport = 1,
    DrivingLicense = 2
}

public enum KycVerificationStatus
{
    Pending = 0,
    Processing = 1,
    Approved = 2,
    Rejected = 3,
    ResubmissionRequired = 4
}

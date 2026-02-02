using Remotra.Core.Entities;

namespace Remotra.Core.Interfaces.Services;

public interface IKycVerificationService
{
    Task<KycVerificationResult> VerifyDocumentAsync(KycDocument document, CancellationToken cancellationToken = default);
    Task<KycVerificationResult> GetVerificationStatusAsync(string verificationId, CancellationToken cancellationToken = default);
}

public class KycVerificationResult
{
    public bool Success { get; set; }
    public string? VerificationId { get; set; }
    public KycVerificationDecision Decision { get; set; }
    public string? RejectionReason { get; set; }
    public Dictionary<string, object>? ExtractedData { get; set; }
    public string? RawResponse { get; set; }
}

public enum KycVerificationDecision
{
    Pending,
    Approved,
    Declined,
    Review
}

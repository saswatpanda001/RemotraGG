using Remotra.Application.Common;
using Remotra.Application.DTOs;
using Remotra.Core.Entities;
using Remotra.Core.Enums;
using Remotra.Core.Interfaces;

namespace Remotra.Application.Services.Implementations;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<UserProfileDto>> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return ServiceResult<UserProfileDto>.Fail("User not found");
        }

        return ServiceResult<UserProfileDto>.Ok(new UserProfileDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            AvatarUrl = user.AvatarUrl,
            Bio = user.SellerBio,
            IsSeller = user.IsSeller,
            EmailConfirmed = user.EmailConfirmed,
            PhoneNumberConfirmed = user.PhoneNumberConfirmed,
            KycStatus = user.KycStatus.ToString(),
            CreatedAt = user.CreatedAt,
            LastSeenAt = user.LastLoginAt
        });
    }

    public async Task<ServiceResult<SellerProfileDto>> GetSellerProfileAsync(Guid sellerId, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(sellerId, cancellationToken);
        if (user == null)
        {
            return ServiceResult<SellerProfileDto>.Fail("Seller not found");
        }

        if (!user.IsSeller)
        {
            return ServiceResult<SellerProfileDto>.Fail("User is not a seller");
        }

        var listingCount = await _unitOfWork.Listings.GetActiveListingCountBySellerAsync(sellerId, cancellationToken);

        return ServiceResult<SellerProfileDto>.Ok(new SellerProfileDto
        {
            Id = user.Id,
            Username = user.Username,
            AvatarUrl = user.AvatarUrl,
            Bio = user.SellerBio,
            Rating = user.SellerRating,
            TotalReviews = user.TotalReviews,
            TotalSales = user.TotalSales,
            TotalListings = listingCount,
            IsOnline = IsUserOnline(user),
            LastSeenAt = user.LastLoginAt,
            JoinedAt = user.CreatedAt,
            IsKycVerified = user.KycStatus == KycStatus.Approved
        });
    }

    public async Task<ServiceResult<UserProfileDto>> UpdateProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return ServiceResult<UserProfileDto>.Fail("User not found");
        }

        if (request.AvatarUrl != null)
        {
            user.UpdateAvatar(request.AvatarUrl);
        }

        if (request.PhoneNumber != null)
        {
            user.SetPhoneNumber(request.PhoneNumber);
        }

        if (request.Bio != null && user.IsSeller)
        {
            user.UpdateSellerBio(request.Bio);
        }

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetProfileAsync(userId, cancellationToken);
    }

    public async Task<ServiceResult> BecomeSellerAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return ServiceResult.Fail("User not found");
        }

        if (user.IsSeller)
        {
            return ServiceResult.Fail("User is already a seller");
        }

        if (!user.PhoneNumberConfirmed)
        {
            return ServiceResult.Fail("Phone number must be verified to become a seller");
        }

        user.EnableSellerMode();
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<UserStatsDto>> GetStatsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        // Run user fetch and stats query in parallel
        var userTask = _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        var statsTask = _unitOfWork.Users.GetUserStatsAsync(userId, cancellationToken);

        await Task.WhenAll(userTask, statsTask);

        var user = await userTask;
        if (user == null)
        {
            return ServiceResult<UserStatsDto>.Fail("User not found");
        }

        var stats = await statsTask;
        if (stats == null)
        {
            return ServiceResult<UserStatsDto>.Fail("Failed to retrieve user stats");
        }

        return ServiceResult<UserStatsDto>.Ok(new UserStatsDto
        {
            AvailableBalance = user.AvailableBalance,
            PendingBalance = user.PendingBalance,
            TotalOrders = stats.TotalOrders,
            PendingOrders = stats.PendingOrders,
            TotalListings = stats.TotalListings,
            ActiveListings = stats.ActiveListings,
            UnreadMessages = stats.UnreadMessages,
            OpenDisputes = stats.OpenDisputes
        });
    }

    public async Task<ServiceResult<IReadOnlyList<KycDocumentDto>>> GetKycDocumentsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var documents = await _unitOfWork.KycDocuments.FindAsync(d => d.UserId == userId, cancellationToken);

        var result = documents.Select(d => new KycDocumentDto
        {
            Id = d.Id,
            Type = d.DocumentType.ToString(),
            Status = d.VerificationStatus.ToString(),
            FileUrl = d.FrontImageUrl,
            RejectionReason = d.RejectionReason,
            SubmittedAt = d.CreatedAt,
            ReviewedAt = d.VerifiedAt
        }).ToList();

        return ServiceResult<IReadOnlyList<KycDocumentDto>>.Ok(result);
    }

    public async Task<ServiceResult<KycDocumentDto>> SubmitKycAsync(Guid userId, SubmitKycRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return ServiceResult<KycDocumentDto>.Fail("User not found");
        }

        if (user.KycStatus == KycStatus.Approved)
        {
            return ServiceResult<KycDocumentDto>.Fail("KYC is already approved");
        }

        var existingDocument = await _unitOfWork.KycDocuments.FirstOrDefaultAsync(
            d => d.UserId == userId && d.DocumentType == request.DocumentType && d.IsPending(),
            cancellationToken);

        if (existingDocument != null)
        {
            return ServiceResult<KycDocumentDto>.Fail("A document of this type is already pending review");
        }

        var document = KycDocument.Create(
            userId,
            request.DocumentType,
            request.DocumentNumber ?? "",
            request.FileUrl,
            request.FileUrl, // Use same URL for selfie placeholder
            request.FullName,
            request.DateOfBirth ?? DateTime.UtcNow.AddYears(-18));

        user.SetKycStatus(KycStatus.Pending);

        await _unitOfWork.KycDocuments.AddAsync(document, cancellationToken);
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<KycDocumentDto>.Ok(new KycDocumentDto
        {
            Id = document.Id,
            Type = document.DocumentType.ToString(),
            Status = document.VerificationStatus.ToString(),
            FileUrl = document.FrontImageUrl,
            SubmittedAt = document.CreatedAt
        });
    }

    public async Task<ServiceResult> RecordLoginAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return ServiceResult.Fail("User not found");
        }

        user.RecordLogin();
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult.Ok();
    }

    private static bool IsUserOnline(User user)
    {
        return user.LastLoginAt.HasValue &&
               DateTime.UtcNow - user.LastLoginAt.Value < TimeSpan.FromMinutes(5);
    }
}

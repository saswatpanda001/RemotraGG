using Remotra.Application.Common;
using Remotra.Application.DTOs;
using Remotra.Core.Entities;
using Remotra.Core.Enums;
using Remotra.Core.Interfaces;

namespace Remotra.Application.Services.Implementations;

public class ReviewService : IReviewService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReviewService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<ReviewDto>> CreateAsync(Guid buyerId, CreateReviewRequest request, CancellationToken cancellationToken = default)
    {
        var order = await _unitOfWork.Orders.GetWithDetailsAsync(request.OrderId, cancellationToken);
        if (order == null)
        {
            return ServiceResult<ReviewDto>.Fail("Order not found");
        }

        if (order.BuyerId != buyerId)
        {
            return ServiceResult<ReviewDto>.Fail("Only the buyer can review this order");
        }

        if (!order.CanBeReviewed())
        {
            return ServiceResult<ReviewDto>.Fail("You can only review completed orders that haven't been reviewed yet");
        }

        var existingReview = await _unitOfWork.Reviews.FirstOrDefaultAsync(
            r => r.OrderId == request.OrderId, cancellationToken);

        if (existingReview != null)
        {
            return ServiceResult<ReviewDto>.Fail("You have already reviewed this order");
        }

        if (request.Rating < 1 || request.Rating > 5)
        {
            return ServiceResult<ReviewDto>.Fail("Rating must be between 1 and 5");
        }

        var review = Review.Create(
            request.OrderId,
            buyerId,
            order.SellerId,
            order.ListingId,
            request.Rating,
            request.Comment,
            request.IsAnonymous);

        await _unitOfWork.Reviews.AddAsync(review, cancellationToken);
        order.SetReview(review);

        var seller = await _unitOfWork.Users.GetByIdAsync(order.SellerId, cancellationToken);
        if (seller != null)
        {
            var (averageRating, totalReviews) = await _unitOfWork.Reviews.GetSellerRatingStatsAsync(order.SellerId, cancellationToken);
            seller.UpdateRating(averageRating, totalReviews + 1);
            _unitOfWork.Users.Update(seller);
        }

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<ReviewDto>.Ok(MapToDto(review, order));
    }

    public async Task<ServiceResult<PagedResult<ReviewDto>>> GetBySellerAsync(Guid sellerId, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var skip = (page - 1) * pageSize;
        var reviews = await _unitOfWork.Reviews.GetBySellerAsync(sellerId, skip, pageSize, cancellationToken);
        var totalCount = await _unitOfWork.Reviews.CountAsync(r => r.SellerId == sellerId, cancellationToken);

        var items = new List<ReviewDto>();
        foreach (var review in reviews)
        {
            var order = await _unitOfWork.Orders.GetWithDetailsAsync(review.OrderId, cancellationToken);
            items.Add(MapToDto(review, order!));
        }

        return ServiceResult<PagedResult<ReviewDto>>.Ok(
            new PagedResult<ReviewDto>(items, totalCount, page, pageSize));
    }

    public async Task<ServiceResult<ReviewDto>> AddSellerResponseAsync(Guid sellerId, Guid reviewId, AddSellerResponseRequest request, CancellationToken cancellationToken = default)
    {
        var review = await _unitOfWork.Reviews.GetByIdAsync(reviewId, cancellationToken);
        if (review == null)
        {
            return ServiceResult<ReviewDto>.Fail("Review not found");
        }

        if (review.SellerId != sellerId)
        {
            return ServiceResult<ReviewDto>.Fail("You can only respond to reviews on your orders");
        }

        if (review.SellerResponse != null)
        {
            return ServiceResult<ReviewDto>.Fail("You have already responded to this review");
        }

        review.AddSellerResponse(request.Response);
        _unitOfWork.Reviews.Update(review);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var order = await _unitOfWork.Orders.GetWithDetailsAsync(review.OrderId, cancellationToken);
        return ServiceResult<ReviewDto>.Ok(MapToDto(review, order!));
    }

    public async Task<ServiceResult<SellerRatingDto>> GetSellerRatingAsync(Guid sellerId, CancellationToken cancellationToken = default)
    {
        var seller = await _unitOfWork.Users.GetByIdAsync(sellerId, cancellationToken);
        if (seller == null)
        {
            return ServiceResult<SellerRatingDto>.Fail("Seller not found");
        }

        var ratingBreakdown = await _unitOfWork.Reviews.GetRatingDistributionBySellerAsync(sellerId, cancellationToken);

        return ServiceResult<SellerRatingDto>.Ok(new SellerRatingDto
        {
            SellerId = sellerId,
            AverageRating = seller.SellerRating,
            TotalReviews = seller.TotalReviews,
            FiveStarCount = ratingBreakdown.GetValueOrDefault(5, 0),
            FourStarCount = ratingBreakdown.GetValueOrDefault(4, 0),
            ThreeStarCount = ratingBreakdown.GetValueOrDefault(3, 0),
            TwoStarCount = ratingBreakdown.GetValueOrDefault(2, 0),
            OneStarCount = ratingBreakdown.GetValueOrDefault(1, 0)
        });
    }

    public async Task<ServiceResult<IReadOnlyList<ReviewSummaryDto>>> GetRecentAsync(int count = 10, CancellationToken cancellationToken = default)
    {
        var reviews = await _unitOfWork.Reviews.GetRecentReviewsAsync(count, cancellationToken);

        var items = reviews.Select(r => new ReviewSummaryDto
        {
            Id = r.Id,
            Rating = r.Rating,
            Comment = r.Comment,
            HasSellerResponse = r.SellerResponse != null,
            ReviewerName = r.IsAnonymous ? "Anonymous" : r.Reviewer.Username,
            CreatedAt = r.CreatedAt
        }).ToList();

        return ServiceResult<IReadOnlyList<ReviewSummaryDto>>.Ok(items);
    }

    private static ReviewDto MapToDto(Review review, Order order)
    {
        return new ReviewDto
        {
            Id = review.Id,
            Rating = review.Rating,
            Comment = review.Comment,
            SellerResponse = review.SellerResponse,
            SellerRespondedAt = review.SellerRespondedAt,
            IsAnonymous = review.IsAnonymous,
            CreatedAt = review.CreatedAt,
            Reviewer = new ReviewerDto
            {
                Id = review.ReviewerId,
                Username = review.IsAnonymous ? "Anonymous" : review.Reviewer.Username,
                AvatarUrl = review.IsAnonymous ? null : review.Reviewer.AvatarUrl
            },
            Order = new ReviewOrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                ListingTitle = order.Listing.Title
            }
        };
    }
}

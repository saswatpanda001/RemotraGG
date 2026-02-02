using Microsoft.Extensions.Options;
using Remotra.Application.Common;
using Remotra.Application.DTOs;
using Remotra.Application.Settings;
using Remotra.Core.Entities;
using Remotra.Core.Enums;
using Remotra.Core.Interfaces;

namespace Remotra.Application.Services.Implementations;

public class DisputeService : IDisputeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly BusinessSettings _settings;

    public DisputeService(IUnitOfWork unitOfWork, IOptions<BusinessSettings> settings)
    {
        _unitOfWork = unitOfWork;
        _settings = settings.Value;
    }

    public async Task<ServiceResult<DisputeDto>> OpenAsync(Guid userId, OpenDisputeRequest request, CancellationToken cancellationToken = default)
    {
        var order = await _unitOfWork.Orders.GetWithDetailsAsync(request.OrderId, cancellationToken);
        if (order == null)
        {
            return ServiceResult<DisputeDto>.Fail("Order not found");
        }

        if (order.BuyerId != userId && order.SellerId != userId)
        {
            return ServiceResult<DisputeDto>.Fail("You don't have access to this order");
        }

        if (!order.CanBeDisputed())
        {
            return ServiceResult<DisputeDto>.Fail("Dispute window has closed for this order");
        }

        var existingDispute = await _unitOfWork.Disputes.FirstOrDefaultAsync(
            d => d.OrderId == request.OrderId && d.Status != DisputeStatus.Closed,
            cancellationToken);

        if (existingDispute != null)
        {
            return ServiceResult<DisputeDto>.Fail("A dispute already exists for this order");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var dispute = Dispute.Create(order, userId, request.Reason, request.Description, _settings.DisputeDeadlineHours);

            order.OpenDispute();
            order.SetDispute(dispute);

            if (order.EscrowId.HasValue)
            {
                var escrow = await _unitOfWork.Escrows.GetByIdAsync(order.EscrowId.Value, cancellationToken);
                if (escrow != null && escrow.IsHeld())
                {
                    escrow.MarkDisputed();
                    _unitOfWork.Escrows.Update(escrow);
                }
            }

            await _unitOfWork.Disputes.AddAsync(dispute, cancellationToken);
            _unitOfWork.Orders.Update(order);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            var createdDispute = await _unitOfWork.Disputes.GetWithDetailsAsync(dispute.Id, cancellationToken);
            return ServiceResult<DisputeDto>.Ok(MapToDto(createdDispute!, order));
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<ServiceResult<DisputeDto>> GetByIdAsync(Guid userId, Guid disputeId, CancellationToken cancellationToken = default)
    {
        var dispute = await _unitOfWork.Disputes.GetWithDetailsAsync(disputeId, cancellationToken);
        if (dispute == null)
        {
            return ServiceResult<DisputeDto>.Fail("Dispute not found");
        }

        var order = await _unitOfWork.Orders.GetWithDetailsAsync(dispute.OrderId, cancellationToken);

        if (order!.BuyerId != userId && order.SellerId != userId && dispute.OpenedById != userId)
        {
            return ServiceResult<DisputeDto>.Fail("You don't have access to this dispute");
        }

        return ServiceResult<DisputeDto>.Ok(MapToDto(dispute, order));
    }

    public async Task<ServiceResult<IReadOnlyList<DisputeSummaryDto>>> GetUserDisputesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var disputes = await _unitOfWork.Disputes.GetByUserAsync(userId, cancellationToken);

        var result = new List<DisputeSummaryDto>();
        foreach (var dispute in disputes)
        {
            var order = await _unitOfWork.Orders.GetWithDetailsAsync(dispute.OrderId, cancellationToken);
            var otherPartyUsername = order!.BuyerId == userId ? order.Seller.Username : order.Buyer.Username;

            result.Add(new DisputeSummaryDto
            {
                Id = dispute.Id,
                Status = dispute.Status.ToString(),
                Reason = dispute.Reason.ToString(),
                OrderNumber = order.OrderNumber,
                OrderAmount = order.Amount.Amount,
                OtherPartyUsername = otherPartyUsername,
                CreatedAt = dispute.CreatedAt
            });
        }

        return ServiceResult<IReadOnlyList<DisputeSummaryDto>>.Ok(result);
    }

    public async Task<ServiceResult<DisputeDto>> AddEvidenceAsync(Guid userId, Guid disputeId, AddDisputeEvidenceRequest request, CancellationToken cancellationToken = default)
    {
        var dispute = await _unitOfWork.Disputes.GetWithDetailsAsync(disputeId, cancellationToken);
        if (dispute == null)
        {
            return ServiceResult<DisputeDto>.Fail("Dispute not found");
        }

        var order = await _unitOfWork.Orders.GetWithDetailsAsync(dispute.OrderId, cancellationToken);

        if (order!.BuyerId != userId && order.SellerId != userId)
        {
            return ServiceResult<DisputeDto>.Fail("You don't have access to this dispute");
        }

        if (dispute.IsResolved())
        {
            return ServiceResult<DisputeDto>.Fail("Cannot add evidence to a resolved dispute");
        }

        dispute.AddEvidence(userId, request.FileUrl, request.Type, request.Description);
        _unitOfWork.Disputes.Update(dispute);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<DisputeDto>.Ok(MapToDto(dispute, order));
    }

    public async Task<ServiceResult<DisputeDto>> AddMessageAsync(Guid userId, Guid disputeId, AddDisputeMessageRequest request, CancellationToken cancellationToken = default)
    {
        var dispute = await _unitOfWork.Disputes.GetWithDetailsAsync(disputeId, cancellationToken);
        if (dispute == null)
        {
            return ServiceResult<DisputeDto>.Fail("Dispute not found");
        }

        var order = await _unitOfWork.Orders.GetWithDetailsAsync(dispute.OrderId, cancellationToken);

        if (order!.BuyerId != userId && order.SellerId != userId)
        {
            return ServiceResult<DisputeDto>.Fail("You don't have access to this dispute");
        }

        if (dispute.IsResolved())
        {
            return ServiceResult<DisputeDto>.Fail("Cannot add messages to a resolved dispute");
        }

        dispute.AddMessage(userId, request.Content, isAdmin: false);
        _unitOfWork.Disputes.Update(dispute);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<DisputeDto>.Ok(MapToDto(dispute, order));
    }

    public async Task<ServiceResult<IReadOnlyList<DisputeSummaryDto>>> GetPendingDisputesAsync(CancellationToken cancellationToken = default)
    {
        var disputes = await _unitOfWork.Disputes.GetOpenDisputesAsync(cancellationToken);

        var result = new List<DisputeSummaryDto>();
        foreach (var dispute in disputes)
        {
            var order = await _unitOfWork.Orders.GetWithDetailsAsync(dispute.OrderId, cancellationToken);

            result.Add(new DisputeSummaryDto
            {
                Id = dispute.Id,
                Status = dispute.Status.ToString(),
                Reason = dispute.Reason.ToString(),
                OrderNumber = order!.OrderNumber,
                OrderAmount = order.Amount.Amount,
                OtherPartyUsername = order.Buyer.Username,
                CreatedAt = dispute.CreatedAt
            });
        }

        return ServiceResult<IReadOnlyList<DisputeSummaryDto>>.Ok(result);
    }

    public async Task<ServiceResult<DisputeDto>> ResolveAsync(Guid adminId, Guid disputeId, ResolveDisputeRequest request, CancellationToken cancellationToken = default)
    {
        var dispute = await _unitOfWork.Disputes.GetWithDetailsAsync(disputeId, cancellationToken);
        if (dispute == null)
        {
            return ServiceResult<DisputeDto>.Fail("Dispute not found");
        }

        if (dispute.IsResolved())
        {
            return ServiceResult<DisputeDto>.Fail("Dispute is already resolved");
        }

        var order = await _unitOfWork.Orders.GetWithDetailsAsync(dispute.OrderId, cancellationToken);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            switch (request.Resolution)
            {
                case DisputeResolution.FullRefundToBuyer:
                    dispute.ResolveInBuyerFavor(adminId, request.Notes);

                    if (order!.EscrowId.HasValue)
                    {
                        var escrow = await _unitOfWork.Escrows.GetByIdAsync(order.EscrowId.Value, cancellationToken);
                        if (escrow != null)
                        {
                            escrow.Refund("Dispute resolved in buyer's favor");
                            _unitOfWork.Escrows.Update(escrow);
                        }
                    }
                    order.Refund();
                    break;

                case DisputeResolution.PartialRefund:
                    dispute.ResolveInBuyerFavor(adminId, request.Notes);
                    order!.Refund();
                    break;

                case DisputeResolution.ReleaseFundsToSeller:
                case DisputeResolution.Dismissed:
                    dispute.ResolveInSellerFavor(adminId, request.Notes);

                    if (order!.EscrowId.HasValue)
                    {
                        var escrow = await _unitOfWork.Escrows.GetByIdAsync(order.EscrowId.Value, cancellationToken);
                        if (escrow != null)
                        {
                            escrow.Release("Dispute resolved in seller's favor");
                            _unitOfWork.Escrows.Update(escrow);
                        }
                    }
                    order.Complete();

                    var seller = await _unitOfWork.Users.GetByIdAsync(order.SellerId, cancellationToken);
                    if (seller != null)
                    {
                        seller.AddToAvailableBalance(order.SellerEarnings.Amount);
                        seller.IncrementSales();
                        _unitOfWork.Users.Update(seller);
                    }
                    break;
            }

            _unitOfWork.Disputes.Update(dispute);
            _unitOfWork.Orders.Update(order!);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ServiceResult<DisputeDto>.Ok(MapToDto(dispute, order!));
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    private static DisputeDto MapToDto(Dispute dispute, Order order)
    {
        return new DisputeDto
        {
            Id = dispute.Id,
            Status = dispute.Status.ToString(),
            Reason = dispute.Reason.ToString(),
            Description = dispute.Description,
            Resolution = dispute.Resolution,
            ResolutionNotes = null,
            ResolvedAt = dispute.ResolvedAt,
            CreatedAt = dispute.CreatedAt,
            UpdatedAt = dispute.UpdatedAt,
            Order = new DisputeOrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                ListingTitle = order.Listing.Title,
                TotalAmount = order.Amount.Amount,
                Currency = order.Amount.Currency.ToString(),
                Buyer = new DisputeUserDto
                {
                    Id = order.Buyer.Id,
                    Username = order.Buyer.Username,
                    AvatarUrl = order.Buyer.AvatarUrl
                },
                Seller = new DisputeUserDto
                {
                    Id = order.Seller.Id,
                    Username = order.Seller.Username,
                    AvatarUrl = order.Seller.AvatarUrl
                }
            },
            OpenedBy = new DisputeUserDto
            {
                Id = dispute.OpenedBy.Id,
                Username = dispute.OpenedBy.Username,
                AvatarUrl = dispute.OpenedBy.AvatarUrl
            },
            ResolvedBy = dispute.ResolvedByAdmin != null ? new DisputeUserDto
            {
                Id = dispute.ResolvedByAdmin.Id,
                Username = dispute.ResolvedByAdmin.Username,
                AvatarUrl = dispute.ResolvedByAdmin.AvatarUrl
            } : null,
            Evidence = dispute.Evidence.Select(e => new DisputeEvidenceDto
            {
                Id = e.Id,
                Type = e.FileType,
                FileUrl = e.FileUrl,
                Description = e.Description,
                UploadedByUsername = e.UploadedBy.Username,
                UploadedAt = e.CreatedAt
            }).ToList(),
            Messages = dispute.DisputeMessages.OrderBy(m => m.CreatedAt).Select(m => new DisputeMessageDto
            {
                Id = m.Id,
                Content = m.Content,
                IsFromAdmin = m.IsAdminMessage,
                SenderUsername = m.Sender.Username,
                SentAt = m.CreatedAt
            }).ToList()
        };
    }
}

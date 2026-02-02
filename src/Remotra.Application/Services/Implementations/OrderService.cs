using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Remotra.Application.Common;
using Remotra.Application.DTOs;
using Remotra.Application.Settings;
using Remotra.Core.Entities;
using Remotra.Core.Enums;
using Remotra.Core.Interfaces;
using Remotra.Core.Interfaces.Services;

namespace Remotra.Application.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEncryptionService _encryptionService;
    private readonly BusinessSettings _settings;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IUnitOfWork unitOfWork,
        IEncryptionService encryptionService,
        IOptions<BusinessSettings> settings,
        ILogger<OrderService> logger)
    {
        _unitOfWork = unitOfWork;
        _encryptionService = encryptionService;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<ServiceResult<OrderDto>> GetByIdAsync(Guid userId, Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId, cancellationToken);
        if (order == null)
        {
            return ServiceResult<OrderDto>.Fail("Order not found");
        }

        if (order.BuyerId != userId && order.SellerId != userId)
        {
            return ServiceResult<OrderDto>.Fail("You don't have access to this order");
        }

        return ServiceResult<OrderDto>.Ok(MapToDto(order, userId));
    }

    public async Task<ServiceResult<OrderDto>> GetByOrderNumberAsync(Guid userId, string orderNumber, CancellationToken cancellationToken = default)
    {
        var order = await _unitOfWork.Orders.GetByOrderNumberAsync(orderNumber, cancellationToken);
        if (order == null)
        {
            return ServiceResult<OrderDto>.Fail("Order not found");
        }

        if (order.BuyerId != userId && order.SellerId != userId)
        {
            return ServiceResult<OrderDto>.Fail("You don't have access to this order");
        }

        var fullOrder = await _unitOfWork.Orders.GetWithDetailsAsync(order.Id, cancellationToken);
        return ServiceResult<OrderDto>.Ok(MapToDto(fullOrder!, userId));
    }

    public async Task<ServiceResult<PagedResult<OrderSummaryDto>>> GetBuyerOrdersAsync(Guid buyerId, OrderListRequest request, CancellationToken cancellationToken = default)
    {
        var skip = (request.Page - 1) * request.PageSize;
        var orders = await _unitOfWork.Orders.GetOrdersAsync(
            buyerId, null, request.Status, request.FromDate, request.ToDate,
            skip, request.PageSize, cancellationToken);

        var totalCount = await _unitOfWork.Orders.CountAsync(
            o => o.BuyerId == buyerId &&
                 (request.Status == null || o.Status == request.Status) &&
                 (request.FromDate == null || o.CreatedAt >= request.FromDate) &&
                 (request.ToDate == null || o.CreatedAt <= request.ToDate),
            cancellationToken);

        var items = orders.Select(o => MapToSummaryDto(o, buyerId)).ToList();

        return ServiceResult<PagedResult<OrderSummaryDto>>.Ok(
            new PagedResult<OrderSummaryDto>(items, totalCount, request.Page, request.PageSize));
    }

    public async Task<ServiceResult<PagedResult<OrderSummaryDto>>> GetSellerOrdersAsync(Guid sellerId, OrderListRequest request, CancellationToken cancellationToken = default)
    {
        var skip = (request.Page - 1) * request.PageSize;
        var orders = await _unitOfWork.Orders.GetOrdersAsync(
            null, sellerId, request.Status, request.FromDate, request.ToDate,
            skip, request.PageSize, cancellationToken);

        var totalCount = await _unitOfWork.Orders.CountAsync(
            o => o.SellerId == sellerId &&
                 (request.Status == null || o.Status == request.Status) &&
                 (request.FromDate == null || o.CreatedAt >= request.FromDate) &&
                 (request.ToDate == null || o.CreatedAt <= request.ToDate),
            cancellationToken);

        var items = orders.Select(o => MapToSummaryDto(o, sellerId)).ToList();

        return ServiceResult<PagedResult<OrderSummaryDto>>.Ok(
            new PagedResult<OrderSummaryDto>(items, totalCount, request.Page, request.PageSize));
    }

    public async Task<ServiceResult<OrderDto>> CreateAsync(Guid buyerId, CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating order for buyer {BuyerId} on listing {ListingId}", buyerId, request.ListingId);

        var listing = await _unitOfWork.Listings.GetWithDetailsAsync(request.ListingId, cancellationToken);
        if (listing == null)
        {
            _logger.LogWarning("Order creation failed: Listing {ListingId} not found", request.ListingId);
            return ServiceResult<OrderDto>.Fail("Listing not found");
        }

        if (listing.Status != ListingStatus.Active)
        {
            _logger.LogWarning("Order creation failed: Listing {ListingId} not active (status: {Status})", request.ListingId, listing.Status);
            return ServiceResult<OrderDto>.Fail("This listing is not available for purchase");
        }

        if (listing.SellerId == buyerId)
        {
            _logger.LogWarning("Order creation failed: Buyer {BuyerId} attempted to purchase own listing", buyerId);
            return ServiceResult<OrderDto>.Fail("You cannot purchase your own listing");
        }

        if (listing.Stock < request.Quantity)
        {
            _logger.LogWarning("Order creation failed: Insufficient stock ({Stock}) for quantity ({Quantity})", listing.Stock, request.Quantity);
            return ServiceResult<OrderDto>.Fail($"Only {listing.Stock} items available in stock");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            // Create order using the entity factory method
            var order = Order.Create(
                listing,
                buyerId,
                request.PaymentMethod,
                _settings.TransactionFeePercentage,
                _settings.AutoConfirmationHours,
                request.Quantity,
                request.BuyerNotes);

            // Decrement stock (this also increments SoldCount on the listing)
            for (int i = 0; i < request.Quantity; i++)
            {
                listing.DecrementStock();
            }

            await _unitOfWork.Orders.AddAsync(order, cancellationToken);
            _unitOfWork.Listings.Update(listing);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            _logger.LogInformation(
                "Order {OrderNumber} created successfully: Buyer {BuyerId}, Seller {SellerId}, Amount {Amount} {Currency}",
                order.OrderNumber, buyerId, listing.SellerId, order.Amount.Amount, order.Amount.Currency);

            var createdOrder = await _unitOfWork.Orders.GetWithDetailsAsync(order.Id, cancellationToken);
            return ServiceResult<OrderDto>.Ok(MapToDto(createdOrder!, buyerId));
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Order creation failed for buyer {BuyerId} on listing {ListingId}", buyerId, request.ListingId);
            throw;
        }
    }

    public async Task<ServiceResult<OrderDto>> MarkAsPaidAsync(Guid orderId, string paymentReference, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Marking order {OrderId} as paid with reference {PaymentReference}", orderId, paymentReference);

        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId, cancellationToken);
        if (order == null)
        {
            _logger.LogWarning("MarkAsPaid failed: Order {OrderId} not found", orderId);
            return ServiceResult<OrderDto>.Fail("Order not found");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            order.MarkAsPaid(paymentReference, _settings.AutoConfirmationHours);

            // Create escrow when payment is confirmed
            var escrow = Escrow.Create(order);
            escrow.Hold();

            await _unitOfWork.Escrows.AddAsync(escrow, cancellationToken);
            order.SetEscrow(escrow);

            _unitOfWork.Orders.Update(order);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            _logger.LogInformation(
                "Order {OrderNumber} marked as paid. Escrow {EscrowId} created and held. Amount: {Amount} {Currency}",
                order.OrderNumber, escrow.Id, order.Amount.Amount, order.Amount.Currency);

            return ServiceResult<OrderDto>.Ok(MapToDto(order, order.BuyerId));
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "MarkAsPaid failed for order {OrderId}", orderId);
            throw;
        }
    }

    public async Task<ServiceResult<OrderDto>> DeliverAsync(Guid sellerId, Guid orderId, DeliverOrderRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Seller {SellerId} delivering order {OrderId}", sellerId, orderId);

        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId, cancellationToken);
        if (order == null)
        {
            _logger.LogWarning("Delivery failed: Order {OrderId} not found", orderId);
            return ServiceResult<OrderDto>.Fail("Order not found");
        }

        if (order.SellerId != sellerId)
        {
            _logger.LogWarning("Delivery failed: Seller {SellerId} attempted to deliver order {OrderId} belonging to {ActualSellerId}",
                sellerId, orderId, order.SellerId);
            return ServiceResult<OrderDto>.Fail("You can only deliver your own orders");
        }

        if (order.Status != OrderStatus.Paid && order.Status != OrderStatus.Processing)
        {
            _logger.LogWarning("Delivery failed: Order {OrderNumber} has invalid status {Status}", order.OrderNumber, order.Status);
            return ServiceResult<OrderDto>.Fail($"Order cannot be delivered in {order.Status} status");
        }

        string? encryptedDeliveryData = null;
        if (request.DeliveryData != null)
        {
            encryptedDeliveryData = _encryptionService.Encrypt(request.DeliveryData);
        }

        order.Deliver(encryptedDeliveryData);
        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Order {OrderNumber} delivered by seller {SellerId}. Auto-confirm at {AutoConfirmAt}",
            order.OrderNumber, sellerId, order.AutoConfirmAt);

        return ServiceResult<OrderDto>.Ok(MapToDto(order, sellerId));
    }

    public async Task<ServiceResult<OrderDto>> ConfirmAsync(Guid buyerId, Guid orderId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Buyer {BuyerId} confirming order {OrderId}", buyerId, orderId);

        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId, cancellationToken);
        if (order == null)
        {
            _logger.LogWarning("Confirmation failed: Order {OrderId} not found", orderId);
            return ServiceResult<OrderDto>.Fail("Order not found");
        }

        if (order.BuyerId != buyerId)
        {
            _logger.LogWarning("Confirmation failed: User {BuyerId} is not the buyer of order {OrderNumber}", buyerId, order.OrderNumber);
            return ServiceResult<OrderDto>.Fail("Only the buyer can confirm the order");
        }

        if (!order.CanBeConfirmed())
        {
            _logger.LogWarning("Confirmation failed: Order {OrderNumber} cannot be confirmed in status {Status}", order.OrderNumber, order.Status);
            return ServiceResult<OrderDto>.Fail($"Order cannot be confirmed in {order.Status} status");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            order.Complete();

            // Release escrow
            if (order.EscrowId.HasValue)
            {
                var escrow = await _unitOfWork.Escrows.GetByIdAsync(order.EscrowId.Value, cancellationToken);
                if (escrow != null)
                {
                    escrow.Release();
                    _unitOfWork.Escrows.Update(escrow);
                }
            }

            // Credit seller
            var seller = await _unitOfWork.Users.GetByIdAsync(order.SellerId, cancellationToken);
            if (seller != null)
            {
                seller.AddToAvailableBalance(order.SellerEarnings.Amount);
                seller.IncrementSales();
                _unitOfWork.Users.Update(seller);
            }

            _unitOfWork.Orders.Update(order);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            _logger.LogInformation(
                "Order {OrderNumber} confirmed by buyer. Seller {SellerId} credited {Amount} {Currency}",
                order.OrderNumber, order.SellerId, order.SellerEarnings.Amount, order.SellerEarnings.Currency);

            return ServiceResult<OrderDto>.Ok(MapToDto(order, buyerId));
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Confirmation failed for order {OrderNumber}", order.OrderNumber);
            throw;
        }
    }

    public async Task<ServiceResult<OrderDto>> CancelAsync(Guid userId, Guid orderId, string? reason, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("User {UserId} cancelling order {OrderId}. Reason: {Reason}", userId, orderId, reason ?? "No reason provided");

        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId, cancellationToken);
        if (order == null)
        {
            _logger.LogWarning("Cancellation failed: Order {OrderId} not found", orderId);
            return ServiceResult<OrderDto>.Fail("Order not found");
        }

        if (order.BuyerId != userId && order.SellerId != userId)
        {
            _logger.LogWarning("Cancellation failed: User {UserId} has no access to order {OrderNumber}", userId, order.OrderNumber);
            return ServiceResult<OrderDto>.Fail("You don't have access to this order");
        }

        if (!order.CanBeCancelled())
        {
            _logger.LogWarning("Cancellation failed: Order {OrderNumber} cannot be cancelled in status {Status}", order.OrderNumber, order.Status);
            return ServiceResult<OrderDto>.Fail($"Order cannot be cancelled in {order.Status} status");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            order.Cancel(reason ?? "Cancelled by user");

            // Refund escrow if held
            if (order.EscrowId.HasValue)
            {
                var escrow = await _unitOfWork.Escrows.GetByIdAsync(order.EscrowId.Value, cancellationToken);
                if (escrow != null && escrow.IsHeld())
                {
                    escrow.Refund("Order cancelled");
                    _unitOfWork.Escrows.Update(escrow);
                    _logger.LogInformation("Escrow {EscrowId} refunded for cancelled order {OrderNumber}", escrow.Id, order.OrderNumber);
                }
            }

            // Restore stock
            var listing = await _unitOfWork.Listings.GetByIdAsync(order.ListingId, cancellationToken);
            if (listing != null)
            {
                listing.IncrementStock(order.Quantity);
                _unitOfWork.Listings.Update(listing);
            }

            _unitOfWork.Orders.Update(order);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            _logger.LogInformation("Order {OrderNumber} cancelled by user {UserId}. Stock restored: {Quantity}",
                order.OrderNumber, userId, order.Quantity);

            return ServiceResult<OrderDto>.Ok(MapToDto(order, userId));
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Cancellation failed for order {OrderNumber}", order.OrderNumber);
            throw;
        }
    }

    public async Task ProcessAutoConfirmationsAsync(CancellationToken cancellationToken = default)
    {
        var ordersToConfirm = await _unitOfWork.Orders.GetOrdersToAutoConfirmAsync(DateTime.UtcNow, cancellationToken);

        _logger.LogInformation("Processing auto-confirmations. Found {Count} orders eligible for auto-confirm", ordersToConfirm.Count);

        foreach (var order in ordersToConfirm)
        {
            if (!order.ShouldAutoConfirm())
                continue;

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                order.Complete(isAutoConfirm: true);

                // Release escrow
                if (order.EscrowId.HasValue)
                {
                    var escrow = await _unitOfWork.Escrows.GetByIdAsync(order.EscrowId.Value, cancellationToken);
                    if (escrow != null)
                    {
                        escrow.Release($"Auto-confirmed after {_settings.AutoConfirmationHours} hours");
                        _unitOfWork.Escrows.Update(escrow);
                    }
                }

                // Credit seller
                var seller = await _unitOfWork.Users.GetByIdAsync(order.SellerId, cancellationToken);
                if (seller != null)
                {
                    seller.AddToAvailableBalance(order.SellerEarnings.Amount);
                    seller.IncrementSales();
                    _unitOfWork.Users.Update(seller);
                }

                _unitOfWork.Orders.Update(order);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                _logger.LogInformation(
                    "Order {OrderNumber} auto-confirmed. Seller {SellerId} credited {Amount} {Currency}",
                    order.OrderNumber, order.SellerId, order.SellerEarnings.Amount, order.SellerEarnings.Currency);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Auto-confirmation failed for order {OrderNumber}", order.OrderNumber);
            }
        }

        _logger.LogInformation("Auto-confirmation processing completed");
    }

    private OrderDto MapToDto(Order order, Guid currentUserId)
    {
        string? deliveryData = null;
        if (order.DeliveryData != null && order.BuyerId == currentUserId)
        {
            deliveryData = _encryptionService.Decrypt(order.DeliveryData);
        }

        return new OrderDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            Status = order.Status.ToString(),
            Quantity = order.Quantity,
            Amount = order.Amount.Amount,
            TransactionFee = order.TransactionFee.Amount,
            SellerEarnings = order.SellerEarnings.Amount,
            Currency = order.Amount.Currency.ToString(),
            PaymentMethod = order.PaymentMethod.ToString(),
            PaymentStatus = order.PaymentStatus.ToString(),
            PaymentReference = order.PaymentReference,
            DeliveryData = deliveryData,
            DeliveryDataViewed = order.DeliveryDataViewed,
            BuyerNotes = order.BuyerNotes,
            PaidAt = order.PaidAt,
            DeliveredAt = order.DeliveredAt,
            CompletedAt = order.CompletedAt,
            AutoConfirmAt = order.AutoConfirmAt,
            IsAutoConfirmed = order.IsAutoConfirmed,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,
            Buyer = new OrderBuyerDto
            {
                Id = order.Buyer.Id,
                Username = order.Buyer.Username,
                AvatarUrl = order.Buyer.AvatarUrl
            },
            Seller = new OrderSellerDto
            {
                Id = order.Seller.Id,
                Username = order.Seller.Username,
                AvatarUrl = order.Seller.AvatarUrl,
                Rating = order.Seller.SellerRating
            },
            Listing = new OrderListingDto
            {
                Id = order.Listing.Id,
                Title = order.Listing.Title,
                ThumbnailUrl = order.Listing.ImageUrls.FirstOrDefault(),
                GameName = order.Listing.Game.Name
            },
            Escrow = order.Escrow != null ? new OrderEscrowDto
            {
                Id = order.Escrow.Id,
                Status = order.Escrow.Status.ToString(),
                Amount = order.Escrow.Amount.Amount,
                HeldAt = order.Escrow.HeldAt,
                ReleasedAt = order.Escrow.ReleasedAt
            } : null
        };
    }

    private static OrderSummaryDto MapToSummaryDto(Order order, Guid currentUserId)
    {
        return new OrderSummaryDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            Status = order.Status.ToString(),
            Amount = order.Amount.Amount,
            Currency = order.Amount.Currency.ToString(),
            Quantity = order.Quantity,
            ListingTitle = order.Listing.Title,
            ListingThumbnail = order.Listing.ImageUrls.FirstOrDefault(),
            SellerUsername = order.Seller.Username,
            BuyerUsername = order.Buyer.Username,
            CreatedAt = order.CreatedAt,
            AutoConfirmAt = order.AutoConfirmAt
        };
    }
}

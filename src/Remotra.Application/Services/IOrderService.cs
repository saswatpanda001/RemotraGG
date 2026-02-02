using Remotra.Application.Common;
using Remotra.Application.DTOs;

namespace Remotra.Application.Services;

public interface IOrderService
{
    Task<ServiceResult<OrderDto>> GetByIdAsync(Guid userId, Guid orderId, CancellationToken cancellationToken = default);
    Task<ServiceResult<OrderDto>> GetByOrderNumberAsync(Guid userId, string orderNumber, CancellationToken cancellationToken = default);
    Task<ServiceResult<PagedResult<OrderSummaryDto>>> GetBuyerOrdersAsync(Guid buyerId, OrderListRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<PagedResult<OrderSummaryDto>>> GetSellerOrdersAsync(Guid sellerId, OrderListRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<OrderDto>> CreateAsync(Guid buyerId, CreateOrderRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<OrderDto>> MarkAsPaidAsync(Guid orderId, string paymentReference, CancellationToken cancellationToken = default);
    Task<ServiceResult<OrderDto>> DeliverAsync(Guid sellerId, Guid orderId, DeliverOrderRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<OrderDto>> ConfirmAsync(Guid buyerId, Guid orderId, CancellationToken cancellationToken = default);
    Task<ServiceResult<OrderDto>> CancelAsync(Guid userId, Guid orderId, string? reason, CancellationToken cancellationToken = default);
    Task ProcessAutoConfirmationsAsync(CancellationToken cancellationToken = default);
}

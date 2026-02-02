using Remotra.Application.Common;
using Remotra.Application.DTOs;

namespace Remotra.Application.Services;

public interface IPaymentProcessingService
{
    Task<ServiceResult<PaymentDto>> CreatePaymentAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<ServiceResult<PaymentStatusResponse>> GetPaymentStatusAsync(Guid paymentId, CancellationToken cancellationToken = default);
    Task<ServiceResult> ProcessXenditWebhookAsync(XenditWebhookRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult> ProcessCryptoWebhookAsync(CryptoPaymentWebhookRequest request, CancellationToken cancellationToken = default);
    Task ProcessExpiredPaymentsAsync(CancellationToken cancellationToken = default);
}

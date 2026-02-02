using Microsoft.Extensions.Options;
using Remotra.Application.Common;
using Remotra.Application.DTOs;
using Remotra.Application.Settings;
using Remotra.Core.Entities;
using Remotra.Core.Enums;
using Remotra.Core.Interfaces;
using Remotra.Core.Interfaces.Services;

namespace Remotra.Application.Services.Implementations;

public class PaymentProcessingService : IPaymentProcessingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPaymentService _paymentService;
    private readonly ICryptoPaymentService _cryptoPaymentService;
    private readonly BusinessSettings _settings;

    public PaymentProcessingService(
        IUnitOfWork unitOfWork,
        IPaymentService paymentService,
        ICryptoPaymentService cryptoPaymentService,
        IOptions<BusinessSettings> settings)
    {
        _unitOfWork = unitOfWork;
        _paymentService = paymentService;
        _cryptoPaymentService = cryptoPaymentService;
        _settings = settings.Value;
    }

    public async Task<ServiceResult<PaymentDto>> CreatePaymentAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId, cancellationToken);
        if (order == null)
        {
            return ServiceResult<PaymentDto>.Fail("Order not found");
        }

        var payment = await _unitOfWork.Payments.FirstOrDefaultAsync(p => p.OrderId == orderId, cancellationToken);
        if (payment == null)
        {
            return ServiceResult<PaymentDto>.Fail("Payment not found for order");
        }

        if (payment.Status != PaymentStatus.Pending)
        {
            return ServiceResult<PaymentDto>.Fail($"Payment is already {payment.Status}");
        }

        string? paymentUrl = null;
        string? qrCodeUrl = null;

        if (payment.Method == PaymentMethod.CryptoUSDT)
        {
            var cryptoResult = await _cryptoPaymentService.CreatePaymentAsync(
                payment.Amount.Amount,
                payment.Id.ToString(),
                cancellationToken);

            if (cryptoResult.Success)
            {
                payment.SetCryptoPayment(
                    cryptoResult.WalletAddress!,
                    cryptoResult.Amount,
                    cryptoResult.Network);
            }
        }
        else if (payment.Method == PaymentMethod.Qris)
        {
            var qrisResult = await _paymentService.CreateQrisPaymentAsync(order, cancellationToken);

            if (qrisResult.Success)
            {
                payment.SetQrisPayment(qrisResult.ExternalPaymentId!, qrisResult.QrCodeUrl!);
                paymentUrl = qrisResult.PaymentUrl;
                qrCodeUrl = qrisResult.QrCodeUrl;
            }
        }
        else if (payment.Method == PaymentMethod.BankTransfer)
        {
            var bankResult = await _paymentService.CreateBankTransferPaymentAsync(
                order,
                payment.BankCode ?? "BCA",
                cancellationToken);

            if (bankResult.Success)
            {
                payment.SetBankTransferPayment(
                    bankResult.ExternalPaymentId!,
                    bankResult.VirtualAccountNumber!,
                    bankResult.BankCode!);
                paymentUrl = bankResult.PaymentUrl;
            }
        }

        _unitOfWork.Payments.Update(payment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<PaymentDto>.Ok(new PaymentDto
        {
            Id = payment.Id,
            OrderId = payment.OrderId,
            Status = payment.Status.ToString(),
            Method = payment.Method.ToString(),
            Amount = payment.Amount.Amount,
            Currency = payment.Amount.Currency.ToString(),
            TransactionId = payment.ExternalPaymentId,
            PaymentUrl = paymentUrl,
            QrCodeUrl = qrCodeUrl,
            ExpiresAt = payment.ExpiresAt,
            CreatedAt = payment.CreatedAt
        });
    }

    public async Task<ServiceResult<PaymentStatusResponse>> GetPaymentStatusAsync(Guid paymentId, CancellationToken cancellationToken = default)
    {
        var payment = await _unitOfWork.Payments.GetByIdAsync(paymentId, cancellationToken);
        if (payment == null)
        {
            return ServiceResult<PaymentStatusResponse>.Fail("Payment not found");
        }

        return ServiceResult<PaymentStatusResponse>.Ok(new PaymentStatusResponse
        {
            Status = payment.Status.ToString(),
            PaymentUrl = payment.ExternalPaymentUrl,
            ExpiresAt = payment.ExpiresAt,
            IsPaid = payment.Status == PaymentStatus.Completed
        });
    }

    public async Task<ServiceResult> ProcessXenditWebhookAsync(XenditWebhookRequest request, CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(request.ExternalId, out var paymentId))
        {
            return ServiceResult.Fail("Invalid external ID");
        }

        var payment = await _unitOfWork.Payments.GetByIdAsync(paymentId, cancellationToken);
        if (payment == null)
        {
            return ServiceResult.Fail("Payment not found");
        }

        if (payment.Status == PaymentStatus.Completed)
        {
            return ServiceResult.Ok();
        }

        if (request.Status == "PAID" || request.Status == "COMPLETED")
        {
            await ProcessSuccessfulPaymentAsync(payment, request.Id, cancellationToken);
        }
        else if (request.Status == "EXPIRED" || request.Status == "FAILED")
        {
            payment.MarkAsFailed($"Payment {request.Status.ToLower()}");
            _unitOfWork.Payments.Update(payment);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> ProcessCryptoWebhookAsync(CryptoPaymentWebhookRequest request, CancellationToken cancellationToken = default)
    {
        var payment = await _unitOfWork.Payments.FirstOrDefaultAsync(
            p => p.CryptoWalletAddress == request.ToAddress && p.Status == PaymentStatus.Pending,
            cancellationToken);

        if (payment == null)
        {
            return ServiceResult.Fail("Payment not found");
        }

        if (request.Confirmations < 1)
        {
            return ServiceResult.Ok();
        }

        var expectedAmount = payment.Amount.Amount;
        var minAcceptableAmount = expectedAmount * (1 - _settings.CryptoPaymentTolerancePercent / 100);
        if (request.Amount < minAcceptableAmount)
        {
            return ServiceResult.Fail("Insufficient payment amount");
        }

        await ProcessSuccessfulPaymentAsync(payment, request.TransactionHash, cancellationToken);

        return ServiceResult.Ok();
    }

    public async Task ProcessExpiredPaymentsAsync(CancellationToken cancellationToken = default)
    {
        var expiredPayments = await _unitOfWork.Payments.FindAsync(
            p => p.Status == PaymentStatus.Pending && p.ExpiresAt < DateTime.UtcNow,
            cancellationToken);

        foreach (var payment in expiredPayments)
        {
            payment.MarkAsExpired();
            _unitOfWork.Payments.Update(payment);

            var order = await _unitOfWork.Orders.GetByIdAsync(payment.OrderId, cancellationToken);
            if (order != null && order.Status == OrderStatus.Pending)
            {
                order.Cancel("Payment expired");
                _unitOfWork.Orders.Update(order);

                var listing = await _unitOfWork.Listings.GetByIdAsync(order.ListingId, cancellationToken);
                if (listing != null)
                {
                    listing.IncrementStock(order.Quantity);
                    _unitOfWork.Listings.Update(listing);
                }
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task ProcessSuccessfulPaymentAsync(Payment payment, string transactionId, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            payment.MarkAsPaid(transactionId);
            _unitOfWork.Payments.Update(payment);

            var order = await _unitOfWork.Orders.GetWithDetailsAsync(payment.OrderId, cancellationToken);
            if (order != null)
            {
                order.MarkAsPaid(transactionId);
                _unitOfWork.Orders.Update(order);

                var escrow = await _unitOfWork.Escrows.FirstOrDefaultAsync(e => e.OrderId == order.Id, cancellationToken);
                if (escrow != null)
                {
                    escrow.Hold();
                    _unitOfWork.Escrows.Update(escrow);
                }

                // Handle automatic delivery for listings that support it
                var listing = await _unitOfWork.Listings.GetWithDetailsAsync(order.ListingId, cancellationToken);
                if (listing != null && listing.SupportsAutoDelivery())
                {
                    order.Deliver(listing.DeliveryDataEncrypted);
                    _unitOfWork.Orders.Update(order);
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}

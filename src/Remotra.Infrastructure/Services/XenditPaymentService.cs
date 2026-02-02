using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Remotra.Core.Entities;
using Remotra.Core.Enums;
using Remotra.Core.Interfaces.Services;

namespace Remotra.Infrastructure.Services;

public class XenditSettings
{
    public const string SectionName = "Xendit";
    public string ApiKey { get; set; } = string.Empty;
    public string CallbackToken { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://api.xendit.co";
    public bool UseSandbox { get; set; } = true;
}

public class XenditPaymentService : IPaymentService
{
    private readonly XenditSettings _settings;
    private readonly ILogger<XenditPaymentService> _logger;
    private readonly HttpClient _httpClient;

    public XenditPaymentService(
        IOptions<XenditSettings> settings,
        ILogger<XenditPaymentService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _settings = settings.Value;
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient("Xendit");
    }

    public async Task<PaymentResult> CreateQrisPaymentAsync(Order order, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating QRIS payment for order {OrderNumber}, amount {Amount} {Currency}",
            order.OrderNumber, order.Amount.Amount, order.Amount.Currency);

        // TODO: Implement actual Xendit QRIS API integration
        // For now, return a stub response for development
        if (string.IsNullOrEmpty(_settings.ApiKey))
        {
            _logger.LogWarning("Xendit API key not configured, returning stub response");
            return new PaymentResult
            {
                Success = true,
                ExternalPaymentId = $"qris_{Guid.NewGuid():N}",
                QrCodeUrl = $"https://api.xendit.co/qr/{order.Id}/qr-code.png",
                PaymentUrl = $"https://checkout.xendit.co/qris/{order.Id}",
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            };
        }

        // TODO: Real implementation would call Xendit API
        await Task.CompletedTask;

        return new PaymentResult
        {
            Success = true,
            ExternalPaymentId = $"qris_{Guid.NewGuid():N}",
            QrCodeUrl = $"https://api.xendit.co/qr/{order.Id}/qr-code.png",
            PaymentUrl = $"https://checkout.xendit.co/qris/{order.Id}",
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };
    }

    public async Task<PaymentResult> CreateBankTransferPaymentAsync(Order order, string bankCode, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating Bank Transfer payment for order {OrderNumber}, bank {BankCode}, amount {Amount} {Currency}",
            order.OrderNumber, bankCode, order.Amount.Amount, order.Amount.Currency);

        // TODO: Implement actual Xendit Virtual Account API integration
        if (string.IsNullOrEmpty(_settings.ApiKey))
        {
            _logger.LogWarning("Xendit API key not configured, returning stub response");
            var vaNumber = GenerateVirtualAccountNumber(bankCode);
            return new PaymentResult
            {
                Success = true,
                ExternalPaymentId = $"va_{Guid.NewGuid():N}",
                VirtualAccountNumber = vaNumber,
                BankCode = bankCode,
                PaymentUrl = $"https://checkout.xendit.co/va/{order.Id}",
                ExpiresAt = DateTime.UtcNow.AddHours(24)
            };
        }

        await Task.CompletedTask;

        return new PaymentResult
        {
            Success = true,
            ExternalPaymentId = $"va_{Guid.NewGuid():N}",
            VirtualAccountNumber = GenerateVirtualAccountNumber(bankCode),
            BankCode = bankCode,
            PaymentUrl = $"https://checkout.xendit.co/va/{order.Id}",
            ExpiresAt = DateTime.UtcNow.AddHours(24)
        };
    }

    public async Task<PaymentResult> CreateCryptoPaymentAsync(Order order, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating Crypto payment for order {OrderNumber}, amount {Amount} {Currency}",
            order.OrderNumber, order.Amount.Amount, order.Amount.Currency);

        // Crypto payments are handled by CryptoPaymentService, not Xendit
        await Task.CompletedTask;

        return new PaymentResult
        {
            Success = false,
            ErrorMessage = "Crypto payments should use the dedicated crypto payment service"
        };
    }

    public async Task<bool> VerifyPaymentAsync(string externalPaymentId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Verifying payment {ExternalPaymentId}", externalPaymentId);

        // TODO: Implement Xendit payment verification
        await Task.CompletedTask;

        return true;
    }

    public async Task<PaymentStatus> GetPaymentStatusAsync(string externalPaymentId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting payment status for {ExternalPaymentId}", externalPaymentId);

        // TODO: Implement actual status check
        await Task.CompletedTask;

        return PaymentStatus.Pending;
    }

    public async Task<bool> RefundPaymentAsync(Payment payment, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Processing refund for payment {PaymentId}, amount {Amount} {Currency}",
            payment.Id, payment.Amount.Amount, payment.Amount.Currency);

        // TODO: Implement Xendit refund API
        await Task.CompletedTask;

        return true;
    }

    private static string GenerateVirtualAccountNumber(string bankCode)
    {
        var random = new Random();
        var prefix = bankCode switch
        {
            "BCA" => "1177",
            "BNI" => "8808",
            "BRI" => "2648",
            "MANDIRI" => "8807",
            "PERMATA" => "8214",
            _ => "9999"
        };

        return $"{prefix}{random.Next(100000000, 999999999)}";
    }
}

using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Remotra.Application.DTOs;
using Remotra.Application.Services;

namespace Remotra.Api.Endpoints;

public static class PaymentEndpoints
{
    public static RouteGroupBuilder MapPaymentEndpoints(this RouteGroupBuilder group)
    {
        var payments = group.MapGroup("/payments").WithTags("Payments");

        payments.MapPost("/create/{orderId:guid}", CreatePayment)
            .RequireAuthorization()
            .WithName("CreatePayment");

        payments.MapGet("/{id:guid}/status", GetPaymentStatus)
            .RequireAuthorization()
            .WithName("GetPaymentStatus");

        payments.MapPost("/webhook/xendit", XenditWebhook)
            .AllowAnonymous()
            .WithName("XenditWebhook");

        payments.MapPost("/webhook/crypto", CryptoWebhook)
            .AllowAnonymous()
            .WithName("CryptoWebhook");

        return group;
    }

    private static async Task<IResult> CreatePayment(
        Guid orderId,
        IPaymentProcessingService paymentService,
        ILogger<Program> logger,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating payment for order {OrderId}", orderId);

        var result = await paymentService.CreatePaymentAsync(orderId, cancellationToken);
        if (!result.Success)
        {
            logger.LogWarning("Failed to create payment for order {OrderId}: {Error}", orderId, result.Error);
            return Results.BadRequest(new { Error = result.Error });
        }

        logger.LogInformation("Payment created successfully for order {OrderId}", orderId);
        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetPaymentStatus(
        Guid id,
        IPaymentProcessingService paymentService,
        CancellationToken cancellationToken)
    {
        var result = await paymentService.GetPaymentStatusAsync(id, cancellationToken);
        if (!result.Success)
        {
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> XenditWebhook(
        HttpRequest httpRequest,
        [FromBody] XenditWebhookRequest request,
        [FromHeader(Name = "x-callback-token")] string? callbackToken,
        IPaymentProcessingService paymentService,
        IConfiguration configuration,
        ILogger<Program> logger,
        CancellationToken cancellationToken)
    {
        var expectedToken = configuration["PaymentSettings:Xendit:WebhookToken"];

        // Security: Reject if webhook token is configured but not provided or mismatched
        if (string.IsNullOrEmpty(expectedToken))
        {
            logger.LogError("Xendit webhook received but no webhook token configured - rejecting for security");
            return Results.StatusCode(503); // Service Unavailable - webhook not properly configured
        }

        if (string.IsNullOrEmpty(callbackToken))
        {
            logger.LogWarning("Xendit webhook received without callback token from {IP}",
                httpRequest.HttpContext.Connection.RemoteIpAddress);
            return Results.Unauthorized();
        }

        // Constant-time comparison to prevent timing attacks
        if (!CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expectedToken),
            Encoding.UTF8.GetBytes(callbackToken)))
        {
            logger.LogWarning("Xendit webhook received with invalid callback token from {IP}",
                httpRequest.HttpContext.Connection.RemoteIpAddress);
            return Results.Unauthorized();
        }

        logger.LogInformation("Processing Xendit webhook: {Status} for payment {ExternalId}",
            request.Status, request.ExternalId);

        var result = await paymentService.ProcessXenditWebhookAsync(request, cancellationToken);
        if (!result.Success)
        {
            logger.LogError("Failed to process Xendit webhook for {ExternalId}: {Error}",
                request.ExternalId, result.Error);
            return Results.BadRequest(new { Error = result.Error });
        }

        logger.LogInformation("Successfully processed Xendit webhook for {ExternalId}", request.ExternalId);
        return Results.Ok();
    }

    private static async Task<IResult> CryptoWebhook(
        HttpRequest httpRequest,
        [FromBody] CryptoPaymentWebhookRequest request,
        [FromHeader(Name = "x-signature")] string? signature,
        IPaymentProcessingService paymentService,
        IConfiguration configuration,
        ILogger<Program> logger,
        CancellationToken cancellationToken)
    {
        var webhookSecret = configuration["PaymentSettings:Crypto:WebhookSecret"];

        // Security: Reject if webhook secret is configured but signature validation fails
        if (string.IsNullOrEmpty(webhookSecret))
        {
            logger.LogError("Crypto webhook received but no webhook secret configured - rejecting for security");
            return Results.StatusCode(503);
        }

        if (string.IsNullOrEmpty(signature))
        {
            logger.LogWarning("Crypto webhook received without signature from {IP}",
                httpRequest.HttpContext.Connection.RemoteIpAddress);
            return Results.Unauthorized();
        }

        // Verify HMAC signature
        var payload = $"{request.TransactionHash}:{request.ToAddress}:{request.Amount}:{request.Confirmations}";
        var expectedSignature = ComputeHmacSha256(payload, webhookSecret);

        if (!CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expectedSignature),
            Encoding.UTF8.GetBytes(signature)))
        {
            logger.LogWarning("Crypto webhook received with invalid signature from {IP}",
                httpRequest.HttpContext.Connection.RemoteIpAddress);
            return Results.Unauthorized();
        }

        logger.LogInformation("Processing crypto webhook: {TxHash} with {Confirmations} confirmations",
            request.TransactionHash, request.Confirmations);

        var result = await paymentService.ProcessCryptoWebhookAsync(request, cancellationToken);
        if (!result.Success)
        {
            logger.LogError("Failed to process crypto webhook for {TxHash}: {Error}",
                request.TransactionHash, result.Error);
            return Results.BadRequest(new { Error = result.Error });
        }

        logger.LogInformation("Successfully processed crypto webhook for {TxHash}", request.TransactionHash);
        return Results.Ok();
    }

    private static string ComputeHmacSha256(string data, string secret)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}

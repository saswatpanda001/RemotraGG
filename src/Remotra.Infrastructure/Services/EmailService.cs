using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Remotra.Core.Interfaces.Services;

namespace Remotra.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<EmailService> _logger;
    private readonly string _fromEmail;
    private readonly string _fromName;
    private readonly string _apiKey;
    private readonly bool _isEnabled;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger, IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient("Resend");
        _fromEmail = configuration["Email:FromAddress"] ?? "noreply@remotra.gg";
        _fromName = configuration["Email:FromName"] ?? "Remotra.gg";
        _apiKey = configuration["Email:ResendApiKey"] ?? "";
        _isEnabled = !string.IsNullOrEmpty(_apiKey);

        if (_isEnabled)
        {
            _httpClient.BaseAddress = new Uri("https://api.resend.com/");
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }
        else
        {
            _logger.LogWarning("Email service is disabled - no Resend API key configured");
        }
    }

    public async Task SendEmailAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        if (!_isEnabled)
        {
            _logger.LogInformation("[DEV] Would send email to {To}: {Subject}", to, subject);
            return;
        }

        try
        {
            var emailRequest = new
            {
                from = $"{_fromName} <{_fromEmail}>",
                to = new[] { to },
                subject,
                html = htmlBody
            };

            var response = await _httpClient.PostAsJsonAsync("emails", emailRequest, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Email sent successfully to {To}: {Subject}", to, subject);
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError("Failed to send email to {To}. Status: {Status}, Error: {Error}",
                    to, response.StatusCode, errorContent);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception while sending email to {To}: {Subject}", to, subject);
            // Don't throw - email failures shouldn't break the main flow
        }
    }

    public async Task SendEmailConfirmationAsync(string to, string username, string confirmationLink, CancellationToken cancellationToken = default)
    {
        var subject = "Confirm your Remotra.gg email";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
</head>
<body style=""font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; margin: 0; padding: 20px; background-color: #f5f5f5;"">
    <div style=""max-width: 600px; margin: 0 auto; background: white; border-radius: 8px; padding: 40px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);"">
        <h1 style=""color: #1a1a1a; margin-bottom: 24px;"">Welcome to Remotra.gg, {username}!</h1>
        <p style=""color: #666; line-height: 1.6; margin-bottom: 24px;"">Please confirm your email address by clicking the button below:</p>
        <a href=""{confirmationLink}"" style=""display: inline-block; background-color: #6366f1; color: white; padding: 12px 24px; text-decoration: none; border-radius: 6px; font-weight: 600;"">Confirm Email</a>
        <p style=""color: #999; font-size: 14px; margin-top: 32px;"">If you didn't create an account on Remotra.gg, you can ignore this email.</p>
        <hr style=""border: none; border-top: 1px solid #eee; margin: 32px 0;"">
        <p style=""color: #999; font-size: 12px;"">Best regards,<br>The Remotra.gg Team</p>
    </div>
</body>
</html>";

        await SendEmailAsync(to, subject, body, cancellationToken);
    }

    public async Task SendPasswordResetAsync(string to, string username, string resetLink, CancellationToken cancellationToken = default)
    {
        var subject = "Reset your Remotra.gg password";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
</head>
<body style=""font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; margin: 0; padding: 20px; background-color: #f5f5f5;"">
    <div style=""max-width: 600px; margin: 0 auto; background: white; border-radius: 8px; padding: 40px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);"">
        <h1 style=""color: #1a1a1a; margin-bottom: 24px;"">Password Reset Request</h1>
        <p style=""color: #666; line-height: 1.6;"">Hi {username},</p>
        <p style=""color: #666; line-height: 1.6; margin-bottom: 24px;"">We received a request to reset your password. Click the button below to set a new password:</p>
        <a href=""{resetLink}"" style=""display: inline-block; background-color: #6366f1; color: white; padding: 12px 24px; text-decoration: none; border-radius: 6px; font-weight: 600;"">Reset Password</a>
        <p style=""color: #f59e0b; font-size: 14px; margin-top: 24px;"">This link will expire in 24 hours.</p>
        <p style=""color: #999; font-size: 14px; margin-top: 16px;"">If you didn't request this, you can safely ignore this email.</p>
        <hr style=""border: none; border-top: 1px solid #eee; margin: 32px 0;"">
        <p style=""color: #999; font-size: 12px;"">Best regards,<br>The Remotra.gg Team</p>
    </div>
</body>
</html>";

        await SendEmailAsync(to, subject, body, cancellationToken);
    }

    public async Task SendOrderConfirmationAsync(string to, string username, string orderNumber, decimal amount, CancellationToken cancellationToken = default)
    {
        var subject = $"Order Confirmed - {orderNumber}";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
</head>
<body style=""font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; margin: 0; padding: 20px; background-color: #f5f5f5;"">
    <div style=""max-width: 600px; margin: 0 auto; background: white; border-radius: 8px; padding: 40px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);"">
        <h1 style=""color: #22c55e; margin-bottom: 24px;"">✓ Order Confirmed!</h1>
        <p style=""color: #666; line-height: 1.6;"">Hi {username},</p>
        <p style=""color: #666; line-height: 1.6;"">Your order <strong style=""color: #1a1a1a;"">{orderNumber}</strong> has been confirmed.</p>
        <div style=""background: #f8fafc; border-radius: 6px; padding: 16px; margin: 24px 0;"">
            <p style=""margin: 0; color: #666;"">Amount: <strong style=""color: #1a1a1a; font-size: 18px;"">Rp {amount:N0}</strong></p>
        </div>
        <p style=""color: #666; line-height: 1.6;"">The seller will be notified and will process your order shortly.</p>
        <hr style=""border: none; border-top: 1px solid #eee; margin: 32px 0;"">
        <p style=""color: #999; font-size: 12px;"">Best regards,<br>The Remotra.gg Team</p>
    </div>
</body>
</html>";

        await SendEmailAsync(to, subject, body, cancellationToken);
    }

    public async Task SendOrderDeliveredAsync(string to, string username, string orderNumber, CancellationToken cancellationToken = default)
    {
        var subject = $"Order Delivered - {orderNumber}";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
</head>
<body style=""font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; margin: 0; padding: 20px; background-color: #f5f5f5;"">
    <div style=""max-width: 600px; margin: 0 auto; background: white; border-radius: 8px; padding: 40px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);"">
        <h1 style=""color: #3b82f6; margin-bottom: 24px;"">📦 Your Order Has Been Delivered!</h1>
        <p style=""color: #666; line-height: 1.6;"">Hi {username},</p>
        <p style=""color: #666; line-height: 1.6;"">Great news! Your order <strong style=""color: #1a1a1a;"">{orderNumber}</strong> has been delivered.</p>
        <div style=""background: #fef3c7; border-radius: 6px; padding: 16px; margin: 24px 0; border-left: 4px solid #f59e0b;"">
            <p style=""margin: 0; color: #92400e;""><strong>Important:</strong> Please confirm receipt within 2 days, or it will be automatically confirmed.</p>
        </div>
        <p style=""color: #666; line-height: 1.6;"">If there are any issues with your order, you can open a dispute.</p>
        <hr style=""border: none; border-top: 1px solid #eee; margin: 32px 0;"">
        <p style=""color: #999; font-size: 12px;"">Best regards,<br>The Remotra.gg Team</p>
    </div>
</body>
</html>";

        await SendEmailAsync(to, subject, body, cancellationToken);
    }

    public async Task SendOrderCompletedAsync(string to, string username, string orderNumber, decimal earnings, CancellationToken cancellationToken = default)
    {
        var subject = $"Order Completed - {orderNumber}";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
</head>
<body style=""font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; margin: 0; padding: 20px; background-color: #f5f5f5;"">
    <div style=""max-width: 600px; margin: 0 auto; background: white; border-radius: 8px; padding: 40px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);"">
        <h1 style=""color: #22c55e; margin-bottom: 24px;"">💰 Order Completed!</h1>
        <p style=""color: #666; line-height: 1.6;"">Hi {username},</p>
        <p style=""color: #666; line-height: 1.6;"">Order <strong style=""color: #1a1a1a;"">{orderNumber}</strong> has been completed.</p>
        <div style=""background: #dcfce7; border-radius: 6px; padding: 16px; margin: 24px 0; border-left: 4px solid #22c55e;"">
            <p style=""margin: 0; color: #166534;"">Your earnings of <strong style=""font-size: 18px;"">Rp {earnings:N0}</strong> have been added to your available balance.</p>
        </div>
        <p style=""color: #666; line-height: 1.6;"">Thank you for selling on Remotra.gg!</p>
        <hr style=""border: none; border-top: 1px solid #eee; margin: 32px 0;"">
        <p style=""color: #999; font-size: 12px;"">Best regards,<br>The Remotra.gg Team</p>
    </div>
</body>
</html>";

        await SendEmailAsync(to, subject, body, cancellationToken);
    }

    public async Task SendDisputeOpenedAsync(string to, string username, string orderNumber, string reason, CancellationToken cancellationToken = default)
    {
        var subject = $"Dispute Opened - {orderNumber}";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
</head>
<body style=""font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; margin: 0; padding: 20px; background-color: #f5f5f5;"">
    <div style=""max-width: 600px; margin: 0 auto; background: white; border-radius: 8px; padding: 40px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);"">
        <h1 style=""color: #ef4444; margin-bottom: 24px;"">⚠️ Dispute Opened</h1>
        <p style=""color: #666; line-height: 1.6;"">Hi {username},</p>
        <p style=""color: #666; line-height: 1.6;"">A dispute has been opened for order <strong style=""color: #1a1a1a;"">{orderNumber}</strong>.</p>
        <div style=""background: #fef2f2; border-radius: 6px; padding: 16px; margin: 24px 0; border-left: 4px solid #ef4444;"">
            <p style=""margin: 0; color: #991b1b;""><strong>Reason:</strong> {reason}</p>
        </div>
        <p style=""color: #666; line-height: 1.6;"">Please provide any evidence or information to help resolve this dispute.</p>
        <hr style=""border: none; border-top: 1px solid #eee; margin: 32px 0;"">
        <p style=""color: #999; font-size: 12px;"">Best regards,<br>The Remotra.gg Team</p>
    </div>
</body>
</html>";

        await SendEmailAsync(to, subject, body, cancellationToken);
    }

    public async Task SendDisputeResolvedAsync(string to, string username, string orderNumber, string resolution, CancellationToken cancellationToken = default)
    {
        var subject = $"Dispute Resolved - {orderNumber}";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
</head>
<body style=""font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; margin: 0; padding: 20px; background-color: #f5f5f5;"">
    <div style=""max-width: 600px; margin: 0 auto; background: white; border-radius: 8px; padding: 40px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);"">
        <h1 style=""color: #3b82f6; margin-bottom: 24px;"">✓ Dispute Resolved</h1>
        <p style=""color: #666; line-height: 1.6;"">Hi {username},</p>
        <p style=""color: #666; line-height: 1.6;"">The dispute for order <strong style=""color: #1a1a1a;"">{orderNumber}</strong> has been resolved.</p>
        <div style=""background: #f0f9ff; border-radius: 6px; padding: 16px; margin: 24px 0; border-left: 4px solid #3b82f6;"">
            <p style=""margin: 0; color: #1e40af;""><strong>Resolution:</strong> {resolution}</p>
        </div>
        <p style=""color: #666; line-height: 1.6;"">Thank you for your patience.</p>
        <hr style=""border: none; border-top: 1px solid #eee; margin: 32px 0;"">
        <p style=""color: #999; font-size: 12px;"">Best regards,<br>The Remotra.gg Team</p>
    </div>
</body>
</html>";

        await SendEmailAsync(to, subject, body, cancellationToken);
    }

    public async Task SendWithdrawalCompletedAsync(string to, string username, decimal amount, string destination, CancellationToken cancellationToken = default)
    {
        var subject = "Withdrawal Completed";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
</head>
<body style=""font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; margin: 0; padding: 20px; background-color: #f5f5f5;"">
    <div style=""max-width: 600px; margin: 0 auto; background: white; border-radius: 8px; padding: 40px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);"">
        <h1 style=""color: #22c55e; margin-bottom: 24px;"">💸 Withdrawal Completed!</h1>
        <p style=""color: #666; line-height: 1.6;"">Hi {username},</p>
        <p style=""color: #666; line-height: 1.6;"">Your withdrawal has been completed.</p>
        <div style=""background: #dcfce7; border-radius: 6px; padding: 16px; margin: 24px 0;"">
            <p style=""margin: 0 0 8px 0; color: #166534;"">Amount: <strong style=""font-size: 18px;"">Rp {amount:N0}</strong></p>
            <p style=""margin: 0; color: #166534;"">Destination: {destination}</p>
        </div>
        <hr style=""border: none; border-top: 1px solid #eee; margin: 32px 0;"">
        <p style=""color: #999; font-size: 12px;"">Best regards,<br>The Remotra.gg Team</p>
    </div>
</body>
</html>";

        await SendEmailAsync(to, subject, body, cancellationToken);
    }

    public async Task SendKycApprovedAsync(string to, string username, CancellationToken cancellationToken = default)
    {
        var subject = "KYC Verification Approved";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
</head>
<body style=""font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; margin: 0; padding: 20px; background-color: #f5f5f5;"">
    <div style=""max-width: 600px; margin: 0 auto; background: white; border-radius: 8px; padding: 40px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);"">
        <h1 style=""color: #22c55e; margin-bottom: 24px;"">✓ KYC Verification Approved!</h1>
        <p style=""color: #666; line-height: 1.6;"">Hi {username},</p>
        <p style=""color: #666; line-height: 1.6;"">Congratulations! Your KYC verification has been approved.</p>
        <div style=""background: #dcfce7; border-radius: 6px; padding: 16px; margin: 24px 0;"">
            <p style=""margin: 0 0 8px 0; color: #166534; font-weight: 600;"">You can now:</p>
            <ul style=""margin: 0; padding-left: 20px; color: #166534;"">
                <li>Withdraw to Indonesian bank accounts</li>
                <li>Enjoy instant withdrawals</li>
                <li>Display a verified badge on your profile</li>
            </ul>
        </div>
        <hr style=""border: none; border-top: 1px solid #eee; margin: 32px 0;"">
        <p style=""color: #999; font-size: 12px;"">Best regards,<br>The Remotra.gg Team</p>
    </div>
</body>
</html>";

        await SendEmailAsync(to, subject, body, cancellationToken);
    }

    public async Task SendKycRejectedAsync(string to, string username, string reason, CancellationToken cancellationToken = default)
    {
        var subject = "KYC Verification Update";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
</head>
<body style=""font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; margin: 0; padding: 20px; background-color: #f5f5f5;"">
    <div style=""max-width: 600px; margin: 0 auto; background: white; border-radius: 8px; padding: 40px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);"">
        <h1 style=""color: #f59e0b; margin-bottom: 24px;"">KYC Verification Update</h1>
        <p style=""color: #666; line-height: 1.6;"">Hi {username},</p>
        <p style=""color: #666; line-height: 1.6;"">Unfortunately, your KYC verification could not be approved.</p>
        <div style=""background: #fef3c7; border-radius: 6px; padding: 16px; margin: 24px 0; border-left: 4px solid #f59e0b;"">
            <p style=""margin: 0; color: #92400e;""><strong>Reason:</strong> {reason}</p>
        </div>
        <p style=""color: #666; line-height: 1.6;"">You can submit new documents for verification.</p>
        <hr style=""border: none; border-top: 1px solid #eee; margin: 32px 0;"">
        <p style=""color: #999; font-size: 12px;"">Best regards,<br>The Remotra.gg Team</p>
    </div>
</body>
</html>";

        await SendEmailAsync(to, subject, body, cancellationToken);
    }
}

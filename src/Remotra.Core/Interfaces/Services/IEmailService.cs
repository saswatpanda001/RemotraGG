namespace Remotra.Core.Interfaces.Services;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default);
    Task SendEmailConfirmationAsync(string to, string username, string confirmationLink, CancellationToken cancellationToken = default);
    Task SendPasswordResetAsync(string to, string username, string resetLink, CancellationToken cancellationToken = default);
    Task SendOrderConfirmationAsync(string to, string username, string orderNumber, decimal amount, CancellationToken cancellationToken = default);
    Task SendOrderDeliveredAsync(string to, string username, string orderNumber, CancellationToken cancellationToken = default);
    Task SendOrderCompletedAsync(string to, string username, string orderNumber, decimal earnings, CancellationToken cancellationToken = default);
    Task SendDisputeOpenedAsync(string to, string username, string orderNumber, string reason, CancellationToken cancellationToken = default);
    Task SendDisputeResolvedAsync(string to, string username, string orderNumber, string resolution, CancellationToken cancellationToken = default);
    Task SendWithdrawalCompletedAsync(string to, string username, decimal amount, string destination, CancellationToken cancellationToken = default);
    Task SendKycApprovedAsync(string to, string username, CancellationToken cancellationToken = default);
    Task SendKycRejectedAsync(string to, string username, string reason, CancellationToken cancellationToken = default);
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Remotra.Api.Hubs;

[Authorize]
public class NotificationHub : Hub
{
    private readonly ILogger<NotificationHub> _logger;

    public NotificationHub(ILogger<NotificationHub> logger)
    {
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        var userId = Context.UserIdentifier;
        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
            _logger.LogInformation("User {UserId} connected to notifications", userId);
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.UserIdentifier;
        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user_{userId}");
            _logger.LogInformation("User {UserId} disconnected from notifications", userId);
        }

        await base.OnDisconnectedAsync(exception);
    }
}

// Service to send notifications from anywhere in the application
public interface INotificationService
{
    Task SendToUserAsync(string userId, string type, object data);
    Task SendOrderUpdateAsync(string userId, Guid orderId, string status);
    Task SendNewMessageAsync(string userId, Guid conversationId, string senderName);
    Task SendDisputeUpdateAsync(string userId, Guid disputeId, string status);
    Task SendWithdrawalUpdateAsync(string userId, Guid withdrawalId, string status);
}

public class SignalRNotificationService : INotificationService
{
    private readonly IHubContext<NotificationHub> _hubContext;

    public SignalRNotificationService(IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task SendToUserAsync(string userId, string type, object data)
    {
        await _hubContext.Clients.Group($"user_{userId}").SendAsync("Notification", new
        {
            Type = type,
            Data = data,
            Timestamp = DateTime.UtcNow
        });
    }

    public async Task SendOrderUpdateAsync(string userId, Guid orderId, string status)
    {
        await SendToUserAsync(userId, "ORDER_UPDATE", new
        {
            OrderId = orderId,
            Status = status
        });
    }

    public async Task SendNewMessageAsync(string userId, Guid conversationId, string senderName)
    {
        await SendToUserAsync(userId, "NEW_MESSAGE", new
        {
            ConversationId = conversationId,
            SenderName = senderName
        });
    }

    public async Task SendDisputeUpdateAsync(string userId, Guid disputeId, string status)
    {
        await SendToUserAsync(userId, "DISPUTE_UPDATE", new
        {
            DisputeId = disputeId,
            Status = status
        });
    }

    public async Task SendWithdrawalUpdateAsync(string userId, Guid withdrawalId, string status)
    {
        await SendToUserAsync(userId, "WITHDRAWAL_UPDATE", new
        {
            WithdrawalId = withdrawalId,
            Status = status
        });
    }
}

using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Remotra.Application.DTOs;
using Remotra.Application.Services;

namespace Remotra.Api.Endpoints;

public static class MessageEndpoints
{
    public static RouteGroupBuilder MapMessageEndpoints(this RouteGroupBuilder group)
    {
        var messages = group.MapGroup("/messages").WithTags("Messages");

        messages.MapGet("/conversations", GetConversations)
            .RequireAuthorization()
            .WithName("GetConversations");

        messages.MapGet("/conversations/{id:guid}", GetConversation)
            .RequireAuthorization()
            .WithName("GetConversation");

        messages.MapPost("/conversations", StartConversation)
            .RequireAuthorization()
            .WithName("StartConversation");

        messages.MapPost("/conversations/{id:guid}/messages", SendMessage)
            .RequireAuthorization()
            .WithName("SendMessage");

        messages.MapPost("/conversations/{id:guid}/read", MarkAsRead)
            .RequireAuthorization()
            .WithName("MarkAsRead");

        messages.MapGet("/unread-count", GetUnreadCount)
            .RequireAuthorization()
            .WithName("GetUnreadCount");

        return group;
    }

    private static async Task<IResult> GetConversations(
        ClaimsPrincipal user,
        IMessageService messageService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await messageService.GetConversationsAsync(userId.Value, cancellationToken);
        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetConversation(
        Guid id,
        ClaimsPrincipal user,
        IMessageService messageService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await messageService.GetConversationAsync(userId.Value, id, cancellationToken);
        if (!result.Success)
        {
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> StartConversation(
        ClaimsPrincipal user,
        [FromBody] StartConversationRequest request,
        IMessageService messageService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await messageService.StartConversationAsync(userId.Value, request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Created($"/api/v1/messages/conversations/{result.Data!.Id}", result.Data);
    }

    private static async Task<IResult> SendMessage(
        Guid id,
        ClaimsPrincipal user,
        [FromBody] SendMessageRequestDto request,
        IMessageService messageService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var sendRequest = new SendMessageRequest
        {
            ConversationId = id,
            Content = request.Content,
            Type = request.Type,
            AttachmentUrl = request.AttachmentUrl
        };

        var result = await messageService.SendMessageAsync(userId.Value, sendRequest, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> MarkAsRead(
        Guid id,
        ClaimsPrincipal user,
        IMessageService messageService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await messageService.MarkAsReadAsync(userId.Value, id, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok();
    }

    private static async Task<IResult> GetUnreadCount(
        ClaimsPrincipal user,
        IMessageService messageService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await messageService.GetUnreadCountAsync(userId.Value, cancellationToken);
        return Results.Ok(new { UnreadCount = result.Data });
    }

    private static Guid? GetUserId(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirstValue("app_user_id");
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return null;
        }
        return userId;
    }
}

public record SendMessageRequestDto(
    string Content,
    Remotra.Core.Enums.MessageType Type = Remotra.Core.Enums.MessageType.Text,
    string? AttachmentUrl = null);

using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Remotra.Application.DTOs;
using Remotra.Application.Services;
using Remotra.Core.Enums;

namespace Remotra.Api.Endpoints;

public static class OrderEndpoints
{
    public static RouteGroupBuilder MapOrderEndpoints(this RouteGroupBuilder group)
    {
        var orders = group.MapGroup("/orders").WithTags("Orders");

        orders.MapPost("/", CreateOrder)
            .RequireAuthorization()
            .WithName("CreateOrder");

        orders.MapGet("/my/purchases", GetMyPurchases)
            .RequireAuthorization()
            .WithName("GetMyPurchases");

        orders.MapGet("/my/sales", GetMySales)
            .RequireAuthorization("RequireSeller")
            .WithName("GetMySales");

        orders.MapGet("/{id:guid}", GetOrderById)
            .RequireAuthorization()
            .WithName("GetOrderById");

        orders.MapGet("/number/{orderNumber}", GetOrderByNumber)
            .RequireAuthorization()
            .WithName("GetOrderByNumber");

        orders.MapPost("/{id:guid}/deliver", DeliverOrder)
            .RequireAuthorization("RequireSeller")
            .WithName("DeliverOrder");

        orders.MapPost("/{id:guid}/confirm", ConfirmOrder)
            .RequireAuthorization()
            .WithName("ConfirmOrder");

        orders.MapPost("/{id:guid}/cancel", CancelOrder)
            .RequireAuthorization()
            .WithName("CancelOrder");

        return group;
    }

    private static async Task<IResult> CreateOrder(
        ClaimsPrincipal user,
        [FromBody] CreateOrderRequest request,
        IOrderService orderService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await orderService.CreateAsync(userId.Value, request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Created($"/api/v1/orders/{result.Data!.Id}", result.Data);
    }

    private static async Task<IResult> GetMyPurchases(
        ClaimsPrincipal user,
        [AsParameters] OrderListParams listParams,
        IOrderService orderService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var request = new OrderListRequest
        {
            Status = listParams.status,
            FromDate = listParams.fromDate,
            ToDate = listParams.toDate,
            Page = listParams.page ?? 1,
            PageSize = Math.Min(listParams.pageSize ?? 20, 50)
        };

        var result = await orderService.GetBuyerOrdersAsync(userId.Value, request, cancellationToken);
        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetMySales(
        ClaimsPrincipal user,
        [AsParameters] OrderListParams listParams,
        IOrderService orderService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var request = new OrderListRequest
        {
            Status = listParams.status,
            FromDate = listParams.fromDate,
            ToDate = listParams.toDate,
            Page = listParams.page ?? 1,
            PageSize = Math.Min(listParams.pageSize ?? 20, 50)
        };

        var result = await orderService.GetSellerOrdersAsync(userId.Value, request, cancellationToken);
        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetOrderById(
        Guid id,
        ClaimsPrincipal user,
        IOrderService orderService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await orderService.GetByIdAsync(userId.Value, id, cancellationToken);
        if (!result.Success)
        {
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetOrderByNumber(
        string orderNumber,
        ClaimsPrincipal user,
        IOrderService orderService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await orderService.GetByOrderNumberAsync(userId.Value, orderNumber, cancellationToken);
        if (!result.Success)
        {
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> DeliverOrder(
        Guid id,
        ClaimsPrincipal user,
        [FromBody] DeliverOrderRequest request,
        IOrderService orderService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await orderService.DeliverAsync(userId.Value, id, request, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> ConfirmOrder(
        Guid id,
        ClaimsPrincipal user,
        IOrderService orderService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await orderService.ConfirmAsync(userId.Value, id, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> CancelOrder(
        Guid id,
        ClaimsPrincipal user,
        [FromBody] CancelOrderRequestDto? request,
        IOrderService orderService,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user);
        if (userId == null)
        {
            return Results.Unauthorized();
        }

        var result = await orderService.CancelAsync(userId.Value, id, request?.Reason, cancellationToken);
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        return Results.Ok(result.Data);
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

public class OrderListParams
{
    public OrderStatus? status { get; set; }
    public DateTime? fromDate { get; set; }
    public DateTime? toDate { get; set; }
    public int? page { get; set; }
    public int? pageSize { get; set; }
}

public record CancelOrderRequestDto(string? Reason);

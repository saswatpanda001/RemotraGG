using Remotra.Api.Endpoints;

namespace Remotra.Api.Extensions;

public static class EndpointExtensions
{
    public static WebApplication MapEndpoints(this WebApplication app)
    {
        var apiGroup = app.MapGroup("/api/v1");

        // Auth endpoints
        apiGroup.MapAuthEndpoints();

        // User endpoints
        apiGroup.MapUserEndpoints();

        // Game endpoints
        apiGroup.MapGameEndpoints();

        // Listing endpoints
        apiGroup.MapListingEndpoints();

        // Order endpoints
        apiGroup.MapOrderEndpoints();

        // Payment endpoints
        apiGroup.MapPaymentEndpoints();

        // Message endpoints
        apiGroup.MapMessageEndpoints();

        // Review endpoints
        apiGroup.MapReviewEndpoints();

        // Dispute endpoints
        apiGroup.MapDisputeEndpoints();

        // Withdrawal endpoints
        apiGroup.MapWithdrawalEndpoints();

        // Health check
        app.MapGet("/health", () => Results.Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow }))
            .WithTags("Health");

        return app;
    }
}

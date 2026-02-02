using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Remotra.Application.Services;
using Remotra.Application.Services.Implementations;
using Remotra.Application.Settings;

namespace Remotra.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure business settings
        services.Configure<BusinessSettings>(configuration.GetSection(BusinessSettings.SectionName));

        // Register services
        services.AddScoped<IListingService, ListingService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IGameService, GameService>();
        services.AddScoped<IMessageService, MessageService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IDisputeService, DisputeService>();
        services.AddScoped<IWithdrawalService, WithdrawalService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IPaymentProcessingService, PaymentProcessingService>();

        return services;
    }
}

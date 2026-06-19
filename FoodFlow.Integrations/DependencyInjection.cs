using FoodFlow.Application.Abstractions;
using FoodFlow.Integrations.Marketplace;
using Microsoft.Extensions.DependencyInjection;

namespace FoodFlow.Integrations;

public static class DependencyInjection
{
    public static IServiceCollection AddIntegrations(this IServiceCollection services)
    {
        services.AddSingleton<FakeMarketplaceIntegrationService>();
        services.AddSingleton<IMarketplaceIntegrationService>(provider => provider.GetRequiredService<FakeMarketplaceIntegrationService>());
        services.AddSingleton<IFakeMarketplaceAdminService>(provider => provider.GetRequiredService<FakeMarketplaceIntegrationService>());
        services.AddScoped<IIntegrationAppService, MarketplaceSyncService>();
        services.AddHostedService<MarketplaceOrderSyncWorker>();
        return services;
    }
}

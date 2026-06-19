using System.Collections.Concurrent;
using FoodFlow.Domain.Enums;

namespace FoodFlow.Integrations.Marketplace;

public sealed class FakeMarketplaceIntegrationService : IMarketplaceIntegrationService, IFakeMarketplaceAdminService
{
    private readonly ConcurrentDictionary<string, MarketplaceEventDto> _events = new();
    private readonly ConcurrentDictionary<string, MarketplaceOrderDetailsDto> _orders = new();
    private readonly IHttpClientFactory _httpClientFactory;
    private static readonly string[][] ProductScenarios =
    [
        ["X-Burger", "Refrigerante lata"],
        ["X-Bacon", "Refrigerante lata"],
        ["Combo Burger"],
        ["Coxinha", "Café expresso"]
    ];

    public FakeMarketplaceIntegrationService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public Task<MarketplaceEventDto> GenerateFakeOrderAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        var externalOrderId = $"MKP-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}";
        var eventId = $"EVT-{Guid.NewGuid():N}";
        var scenario = ProductScenarios[Random.Shared.Next(ProductScenarios.Length)];

        var details = new MarketplaceOrderDetailsDto(
            externalOrderId,
            CustomerName: $"Cliente Marketplace {Random.Shared.Next(100, 999)}",
            CustomerPhone: $"+55119{Random.Shared.Next(10000000, 99999999)}",
            DeliveryFee: 6.90m,
            Notes: "Pedido gerado pela integracao fake",
            Items: scenario.Select(product => new MarketplaceOrderItemDto(product, 1, null)).ToList());

        _orders[externalOrderId] = details;
        var marketplaceEvent = new MarketplaceEventDto(companyId, eventId, externalOrderId, "ORDER_CREATED");
        _events[marketplaceEvent.EventId] = marketplaceEvent;
        return Task.FromResult(marketplaceEvent);
    }

    public Task<IReadOnlyList<MarketplaceEventDto>> GetNewEventsAsync(CancellationToken cancellationToken = default)
    {
        _ = _httpClientFactory.CreateClient("FakeMarketplace");

        return Task.FromResult<IReadOnlyList<MarketplaceEventDto>>(_events.Values.ToList());
    }

    public Task<MarketplaceOrderDetailsDto?> GetOrderDetailsAsync(string externalOrderId, CancellationToken cancellationToken = default)
    {
        _orders.TryGetValue(externalOrderId, out var order);
        return Task.FromResult(order);
    }

    public Task ConfirmEventAsync(string eventId, CancellationToken cancellationToken = default)
    {
        _events.TryRemove(eventId, out _);
        return Task.CompletedTask;
    }

    public Task UpdateOrderStatusAsync(string externalOrderId, OrderStatus status, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}

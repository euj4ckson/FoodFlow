using FoodFlow.Domain.Enums;

namespace FoodFlow.Integrations.Marketplace;

public record MarketplaceEventDto(Guid CompanyId, string EventId, string ExternalOrderId, string Type);

public record MarketplaceOrderItemDto(string ProductName, int Quantity, string? Notes);

public record MarketplaceOrderDetailsDto(
    string ExternalOrderId,
    string CustomerName,
    string CustomerPhone,
    decimal DeliveryFee,
    string? Notes,
    IReadOnlyList<MarketplaceOrderItemDto> Items);

public interface IMarketplaceIntegrationService
{
    Task<IReadOnlyList<MarketplaceEventDto>> GetNewEventsAsync(CancellationToken cancellationToken = default);
    Task<MarketplaceOrderDetailsDto?> GetOrderDetailsAsync(string externalOrderId, CancellationToken cancellationToken = default);
    Task ConfirmEventAsync(string eventId, CancellationToken cancellationToken = default);
    Task UpdateOrderStatusAsync(string externalOrderId, OrderStatus status, CancellationToken cancellationToken = default);
}

public interface IFakeMarketplaceAdminService
{
    Task<MarketplaceEventDto> GenerateFakeOrderAsync(Guid companyId, CancellationToken cancellationToken = default);
}

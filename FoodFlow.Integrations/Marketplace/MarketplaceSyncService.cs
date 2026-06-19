using System.Text.Json;
using FoodFlow.Application.Abstractions;
using FoodFlow.Application.Common;
using FoodFlow.Application.DTOs;
using FoodFlow.Application.Mapping;
using FoodFlow.Domain.Entities;
using FoodFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FoodFlow.Integrations.Marketplace;

public sealed class MarketplaceSyncService : IIntegrationAppService
{
    private readonly IFoodFlowDbContext _db;
    private readonly IMarketplaceIntegrationService _marketplace;
    private readonly IFakeMarketplaceAdminService _fakeAdmin;
    private readonly IOrderService _orders;
    private readonly ILogger<MarketplaceSyncService> _logger;

    public MarketplaceSyncService(
        IFoodFlowDbContext db,
        IMarketplaceIntegrationService marketplace,
        IFakeMarketplaceAdminService fakeAdmin,
        IOrderService orders,
        ILogger<MarketplaceSyncService> logger)
    {
        _db = db;
        _marketplace = marketplace;
        _fakeAdmin = fakeAdmin;
        _orders = orders;
        _logger = logger;
    }

    public async Task<FakeMarketplaceEventResponse> GenerateFakeOrderAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        if (!await _db.Companies.AsNoTracking().AnyAsync(company => company.Id == companyId && company.IsActive, cancellationToken))
        {
            throw new BusinessRuleException("Empresa inativa ou inexistente.");
        }

        var marketplaceEvent = await _fakeAdmin.GenerateFakeOrderAsync(companyId, cancellationToken);
        _logger.LogInformation(
            "Pedido fake marketplace gerado. CompanyId: {CompanyId}. EventId: {EventId}. ExternalOrderId: {ExternalOrderId}",
            companyId,
            marketplaceEvent.EventId,
            marketplaceEvent.ExternalOrderId);
        return new FakeMarketplaceEventResponse(marketplaceEvent.EventId, marketplaceEvent.ExternalOrderId);
    }

    public async Task<IntegrationSyncResultResponse> SyncMarketplaceAsync(Guid? companyId = null, CancellationToken cancellationToken = default)
    {
        var events = await _marketplace.GetNewEventsAsync(cancellationToken);
        if (companyId.HasValue)
        {
            events = events.Where(marketplaceEvent => marketplaceEvent.CompanyId == companyId.Value).ToList();
        }

        var created = 0;
        var errors = 0;

        foreach (var marketplaceEvent in events)
        {
            var company = await _db.Companies
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == marketplaceEvent.CompanyId && item.IsActive, cancellationToken);
            if (company is null)
            {
                errors++;
                _logger.LogWarning("Marketplace event {EventId} ignored because no active company exists.", marketplaceEvent.EventId);
                continue;
            }

            try
            {
                if (await _db.IntegrationEvents
                        .AsNoTracking()
                        .AnyAsync(item => item.CompanyId == company.Id && item.ExternalEventId == marketplaceEvent.EventId, cancellationToken))
                {
                    await _marketplace.ConfirmEventAsync(marketplaceEvent.EventId, cancellationToken);
                    continue;
                }

                var details = await _marketplace.GetOrderDetailsAsync(marketplaceEvent.ExternalOrderId, cancellationToken)
                    ?? throw new BusinessRuleException("Pedido externo nao encontrado.");

                var order = await CreateInternalOrderAsync(company.Id, details, cancellationToken);
                var payload = JsonSerializer.Serialize(details);

                _db.MarketplaceOrders.Add(new MarketplaceOrder
                {
                    CompanyId = company.Id,
                    OrderId = order.Id,
                    ExternalOrderId = details.ExternalOrderId,
                    Status = "Imported",
                    Payload = payload
                });

                _db.IntegrationEvents.Add(new IntegrationEvent
                {
                    CompanyId = company.Id,
                    ExternalEventId = marketplaceEvent.EventId,
                    ExternalOrderId = marketplaceEvent.ExternalOrderId,
                    Type = marketplaceEvent.Type,
                    Status = "Processed",
                    Payload = JsonSerializer.Serialize(marketplaceEvent),
                    ProcessedAt = DateTime.UtcNow
                });

                _db.IntegrationLogs.Add(new IntegrationLog
                {
                    CompanyId = company.Id,
                    Level = "Information",
                    Message = "Pedido marketplace importado",
                    Details = $"Pedido interno {order.OrderNumber} criado a partir de {details.ExternalOrderId}."
                });

                await _db.SaveChangesAsync(cancellationToken);
                await _marketplace.ConfirmEventAsync(marketplaceEvent.EventId, cancellationToken);
                _logger.LogInformation(
                    "Pedido marketplace importado. CompanyId: {CompanyId}. EventId: {EventId}. ExternalOrderId: {ExternalOrderId}. OrderId: {OrderId}",
                    company.Id,
                    marketplaceEvent.EventId,
                    marketplaceEvent.ExternalOrderId,
                    order.Id);
                created++;
            }
            catch (Exception ex)
            {
                errors++;
                _logger.LogError(ex, "Erro ao sincronizar evento marketplace {EventId}.", marketplaceEvent.EventId);
                _db.IntegrationLogs.Add(new IntegrationLog
                {
                    CompanyId = company.Id,
                    Level = "Error",
                    Message = "Falha ao importar pedido marketplace",
                    Details = ex.Message
                });
                await _db.SaveChangesAsync(cancellationToken);
            }
        }

        _logger.LogInformation(
            "Sincronizacao marketplace concluida. CompanyId: {CompanyId}. Events: {Events}. Created: {Created}. Errors: {Errors}",
            companyId,
            events.Count,
            created,
            errors);
        return new IntegrationSyncResultResponse(events.Count, created, errors);
    }

    public async Task<IReadOnlyList<IntegrationLogResponse>> GetLogsAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _db.IntegrationLogs
            .AsNoTracking()
            .Where(log => log.CompanyId == companyId)
            .OrderByDescending(log => log.CreatedAt)
            .Take(100)
            .Select(log => log.ToResponse())
            .ToListAsync(cancellationToken);
    }

    private async Task<OrderResponse> CreateInternalOrderAsync(Guid companyId, MarketplaceOrderDetailsDto details, CancellationToken cancellationToken)
    {
        var productNames = details.Items.Select(item => item.ProductName).Distinct().ToList();
        var products = await _db.Products
            .AsNoTracking()
            .Where(product => product.CompanyId == companyId && productNames.Contains(product.Name))
            .ToDictionaryAsync(product => product.Name, cancellationToken);

        var orderItems = new List<CreateOrderItemRequest>();
        foreach (var item in details.Items)
        {
            if (!products.TryGetValue(item.ProductName, out var product))
            {
                throw new BusinessRuleException($"Produto marketplace nao mapeado: {item.ProductName}.");
            }

            orderItems.Add(new CreateOrderItemRequest(product.Id, item.Quantity, item.Notes, new List<CreateOrderItemAdditionalRequest>()));
        }

        var customer = await _db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.CompanyId == companyId && item.Phone == details.CustomerPhone, cancellationToken);

        if (customer is null)
        {
            customer = new Customer
            {
                CompanyId = companyId,
                Name = details.CustomerName,
                Phone = details.CustomerPhone
            };
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync(cancellationToken);
        }

        var request = new CreateOrderRequest(
            customer.Id,
            OrderOrigin.Marketplace,
            Discount: 0,
            DeliveryFee: details.DeliveryFee,
            Notes: details.Notes,
            Items: orderItems);

        return await _orders.CreateAsync(companyId, null, request, cancellationToken);
    }
}

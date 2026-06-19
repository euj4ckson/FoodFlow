namespace FoodFlow.Application.DTOs;

public record IntegrationLogResponse(Guid Id, Guid CompanyId, string Level, string Message, string? Details, DateTime CreatedAt);

public record FakeMarketplaceEventResponse(string EventId, string ExternalOrderId);

public record IntegrationSyncResultResponse(int EventsRead, int OrdersCreated, int Errors);

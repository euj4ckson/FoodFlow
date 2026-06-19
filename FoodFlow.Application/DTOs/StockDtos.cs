using FoodFlow.Domain.Enums;

namespace FoodFlow.Application.DTOs;

public record StockItemRequest(string Name, string Unit, decimal CurrentQuantity, decimal MinimumQuantity, bool IsActive);

public record StockItemResponse(Guid Id, Guid CompanyId, string Name, string Unit, decimal CurrentQuantity, decimal MinimumQuantity, bool IsActive);

public record StockMovementRequest(Guid StockItemId, StockMovementType Type, decimal Quantity, string Reason);

public record StockMovementResponse(Guid Id, Guid CompanyId, Guid StockItemId, string StockItemName, StockMovementType Type, decimal Quantity, string Reason, DateTime CreatedAt, Guid? CreatedByUserId);

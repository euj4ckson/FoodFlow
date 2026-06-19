using FoodFlow.Domain.Enums;

namespace FoodFlow.Application.DTOs;

public record CreateOrderItemAdditionalRequest(Guid AdditionalItemId, int Quantity);

public record CreateOrderItemRequest(Guid ProductId, int Quantity, string? Notes, List<CreateOrderItemAdditionalRequest> Additionals);

public record CreateOrderRequest(
    Guid? CustomerId,
    OrderOrigin Origin,
    decimal Discount,
    decimal DeliveryFee,
    string? Notes,
    List<CreateOrderItemRequest> Items);

public record UpdateOrderStatusRequest(OrderStatus Status, string? Notes);

public record CancelOrderRequest(string? Notes);

public record AddPaymentRequest(PaymentMethod Method, decimal Amount);

public record OrderItemAdditionalResponse(Guid Id, Guid AdditionalItemId, string Name, decimal Price, int Quantity, decimal Total);

public record OrderItemResponse(Guid Id, Guid ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal Total, string? Notes, IReadOnlyList<OrderItemAdditionalResponse> Additionals);

public record PaymentResponse(Guid Id, PaymentMethod Method, PaymentStatus Status, decimal Amount, DateTime? PaidAt);

public record OrderStatusHistoryResponse(Guid Id, OrderStatus? OldStatus, OrderStatus NewStatus, Guid? ChangedByUserId, DateTime ChangedAt, string? Notes);

public record OrderResponse(
    Guid Id,
    Guid CompanyId,
    Guid? CustomerId,
    string? CustomerName,
    string OrderNumber,
    OrderOrigin Origin,
    OrderStatus Status,
    PaymentStatus PaymentStatus,
    decimal Subtotal,
    decimal Discount,
    decimal DeliveryFee,
    decimal Total,
    string? Notes,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<OrderItemResponse> Items,
    IReadOnlyList<PaymentResponse> Payments,
    IReadOnlyList<OrderStatusHistoryResponse> History);

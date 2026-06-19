using FoodFlow.Domain.Enums;

namespace FoodFlow.Application.DTOs;

public record DashboardSummaryResponse(decimal RevenueToday, int OrdersToday, int OpenOrders, int LowStockItems, decimal AverageTicket);

public record SalesByPeriodResponse(DateTime Date, decimal Total, int Orders);

public record OrdersByStatusResponse(OrderStatus Status, int Count);

public record TopProductResponse(Guid ProductId, string ProductName, int Quantity, decimal Total);

public record PaymentMethodSummaryResponse(PaymentMethod Method, decimal Total, int Count);

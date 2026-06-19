using FoodFlow.Application.Abstractions;
using FoodFlow.Application.DTOs;
using FoodFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FoodFlow.Application.Services;

public sealed class DashboardService : IDashboardService
{
    private readonly IFoodFlowDbContext _db;

    public DashboardService(IFoodFlowDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardSummaryResponse> SummaryAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;
        var todaysOrders = await _db.Orders
            .AsNoTracking()
            .Where(order => order.CompanyId == companyId && order.CreatedAt >= today && order.Status != OrderStatus.Cancelled)
            .ToListAsync(cancellationToken);

        var revenueToday = todaysOrders.Sum(order => order.Total);
        var ordersToday = todaysOrders.Count;
        var openOrders = await _db.Orders
            .AsNoTracking()
            .CountAsync(order =>
                order.CompanyId == companyId &&
                order.Status != OrderStatus.Delivered &&
                order.Status != OrderStatus.Cancelled,
                cancellationToken);
        var lowStock = await _db.StockItems
            .AsNoTracking()
            .CountAsync(item => item.CompanyId == companyId && item.IsActive && item.CurrentQuantity <= item.MinimumQuantity, cancellationToken);
        var averageTicket = ordersToday == 0 ? 0 : revenueToday / ordersToday;

        return new DashboardSummaryResponse(revenueToday, ordersToday, openOrders, lowStock, averageTicket);
    }

    public async Task<IReadOnlyList<SalesByPeriodResponse>> SalesByPeriodAsync(Guid companyId, DateTime? start, DateTime? end, CancellationToken cancellationToken = default)
    {
        var startDate = (start ?? DateTime.UtcNow.Date.AddDays(-6)).Date;
        var endDate = (end ?? DateTime.UtcNow.Date).Date.AddDays(1);
        var orders = await _db.Orders
            .AsNoTracking()
            .Where(order => order.CompanyId == companyId && order.CreatedAt >= startDate && order.CreatedAt < endDate && order.Status != OrderStatus.Cancelled)
            .ToListAsync(cancellationToken);

        return orders
            .GroupBy(order => order.CreatedAt.Date)
            .OrderBy(group => group.Key)
            .Select(group => new SalesByPeriodResponse(group.Key, group.Sum(order => order.Total), group.Count()))
            .ToList();
    }

    public async Task<IReadOnlyList<OrdersByStatusResponse>> OrdersByStatusAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _db.Orders
            .AsNoTracking()
            .Where(order => order.CompanyId == companyId)
            .GroupBy(order => order.Status)
            .Select(group => new OrdersByStatusResponse(group.Key, group.Count()))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TopProductResponse>> TopProductsAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _db.OrderItems
            .AsNoTracking()
            .Where(item => item.Order != null && item.Order.CompanyId == companyId && item.Order.Status != OrderStatus.Cancelled)
            .GroupBy(item => new { item.ProductId, item.ProductName })
            .Select(group => new TopProductResponse(group.Key.ProductId, group.Key.ProductName, group.Sum(item => item.Quantity), group.Sum(item => item.Total)))
            .OrderByDescending(item => item.Total)
            .Take(10)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PaymentMethodSummaryResponse>> PaymentMethodsAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _db.Payments
            .AsNoTracking()
            .Where(payment => payment.Order != null && payment.Order.CompanyId == companyId && payment.Status == PaymentStatus.Paid)
            .GroupBy(payment => payment.Method)
            .Select(group => new PaymentMethodSummaryResponse(group.Key, group.Sum(payment => payment.Amount), group.Count()))
            .ToListAsync(cancellationToken);
    }
}

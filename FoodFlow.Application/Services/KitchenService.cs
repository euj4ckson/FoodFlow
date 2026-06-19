using FoodFlow.Application.Abstractions;
using FoodFlow.Application.DTOs;
using FoodFlow.Application.Mapping;
using FoodFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FoodFlow.Application.Services;

public sealed class KitchenService : IKitchenService
{
    private readonly IFoodFlowDbContext _db;
    private readonly IOrderService _orders;

    public KitchenService(IFoodFlowDbContext db, IOrderService orders)
    {
        _db = db;
        _orders = orders;
    }

    public async Task<IReadOnlyList<OrderResponse>> ListOrdersAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        var statuses = new[] { OrderStatus.Accepted, OrderStatus.InPreparation, OrderStatus.Ready };
        return await _db.Orders
            .AsNoTracking()
            .Include(order => order.Customer)
            .Include(order => order.Items)
                .ThenInclude(item => item.Additionals)
            .Include(order => order.Payments)
            .Include(order => order.History)
            .Where(order => order.CompanyId == companyId && statuses.Contains(order.Status))
            .OrderBy(order => order.CreatedAt)
            .Select(order => order.ToResponse())
            .ToListAsync(cancellationToken);
    }

    public Task<OrderResponse> StartPreparationAsync(Guid companyId, Guid id, Guid? userId, CancellationToken cancellationToken = default)
    {
        return _orders.UpdateStatusAsync(companyId, id, OrderStatus.InPreparation, userId, "Preparo iniciado", cancellationToken);
    }

    public Task<OrderResponse> MarkReadyAsync(Guid companyId, Guid id, Guid? userId, CancellationToken cancellationToken = default)
    {
        return _orders.UpdateStatusAsync(companyId, id, OrderStatus.Ready, userId, "Pedido pronto", cancellationToken);
    }
}

using FoodFlow.Application.Abstractions;
using FoodFlow.Application.DTOs;
using Microsoft.AspNetCore.SignalR;

namespace FoodFlow.Api.Hubs;

public sealed class SignalROrderNotifier : IOrderNotifier
{
    private readonly IHubContext<OrderHub> _hubContext;

    public SignalROrderNotifier(IHubContext<OrderHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task OrderCreatedAsync(Guid companyId, OrderResponse order, CancellationToken cancellationToken = default)
    {
        return SendAsync(companyId, "OrderCreated", order, cancellationToken);
    }

    public Task OrderStatusChangedAsync(Guid companyId, OrderResponse order, CancellationToken cancellationToken = default)
    {
        return SendAsync(companyId, "OrderStatusChanged", order, cancellationToken);
    }

    public Task PaymentUpdatedAsync(Guid companyId, OrderResponse order, CancellationToken cancellationToken = default)
    {
        return SendAsync(companyId, "PaymentUpdated", order, cancellationToken);
    }

    public Task KitchenOrderUpdatedAsync(Guid companyId, OrderResponse order, CancellationToken cancellationToken = default)
    {
        return SendAsync(companyId, "KitchenOrderUpdated", order, cancellationToken);
    }

    private Task SendAsync(Guid companyId, string method, OrderResponse order, CancellationToken cancellationToken)
    {
        return _hubContext.Clients.Group(OrderHub.GroupName(companyId)).SendAsync(method, order, cancellationToken);
    }
}

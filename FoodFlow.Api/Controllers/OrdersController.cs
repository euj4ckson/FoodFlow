using FoodFlow.Api.Security;
using FoodFlow.Application.Abstractions;
using FoodFlow.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlow.Api.Controllers;

[Route("api/orders")]
public sealed class OrdersController : ApiControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders, ICurrentUserContext currentUser) : base(currentUser)
    {
        _orders = orders;
    }

    [HttpGet]
    [Authorize(Policy = AuthorizationPolicies.ReadOrders)]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> List(CancellationToken cancellationToken)
    {
        return Ok(await _orders.ListAsync(CompanyId, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.ReadOrders)]
    public async Task<ActionResult<OrderResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _orders.GetAsync(CompanyId, id, cancellationToken));
    }

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.ManageOrders)]
    public async Task<ActionResult<OrderResponse>> Create(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _orders.CreateAsync(CompanyId, UserId, request, cancellationToken));
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Policy = AuthorizationPolicies.ManageOrders)]
    public async Task<ActionResult<OrderResponse>> Status(Guid id, UpdateOrderStatusRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _orders.UpdateStatusAsync(CompanyId, id, request.Status, UserId, request.Notes, cancellationToken));
    }

    [HttpPost("{id:guid}/payments")]
    [Authorize(Policy = AuthorizationPolicies.ManageOrders)]
    public async Task<ActionResult<OrderResponse>> Payment(Guid id, AddPaymentRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _orders.AddPaymentAsync(CompanyId, id, request, cancellationToken));
    }

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Policy = AuthorizationPolicies.ManageOrders)]
    public async Task<ActionResult<OrderResponse>> Cancel(Guid id, [FromBody] CancelOrderRequest? request, CancellationToken cancellationToken)
    {
        return Ok(await _orders.CancelAsync(CompanyId, id, UserId, request?.Notes, cancellationToken));
    }
}

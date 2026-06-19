using FoodFlow.Api.Security;
using FoodFlow.Application.Abstractions;
using FoodFlow.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlow.Api.Controllers;

[Route("api/kitchen")]
[Authorize(Policy = AuthorizationPolicies.KitchenAccess)]
public sealed class KitchenController : ApiControllerBase
{
    private readonly IKitchenService _kitchen;

    public KitchenController(IKitchenService kitchen, ICurrentUserContext currentUser) : base(currentUser)
    {
        _kitchen = kitchen;
    }

    [HttpGet("orders")]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> Orders(CancellationToken cancellationToken)
    {
        return Ok(await _kitchen.ListOrdersAsync(CompanyId, cancellationToken));
    }

    [HttpPatch("orders/{id:guid}/start-preparation")]
    public async Task<ActionResult<OrderResponse>> StartPreparation(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _kitchen.StartPreparationAsync(CompanyId, id, UserId, cancellationToken));
    }

    [HttpPatch("orders/{id:guid}/mark-ready")]
    public async Task<ActionResult<OrderResponse>> MarkReady(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _kitchen.MarkReadyAsync(CompanyId, id, UserId, cancellationToken));
    }
}

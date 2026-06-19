using FoodFlow.Api.Security;
using FoodFlow.Application.Abstractions;
using FoodFlow.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlow.Api.Controllers;

[Route("api/stock")]
public sealed class StockController : ApiControllerBase
{
    private readonly IStockService _stock;

    public StockController(IStockService stock, ICurrentUserContext currentUser) : base(currentUser)
    {
        _stock = stock;
    }

    [HttpGet("items")]
    [Authorize(Policy = AuthorizationPolicies.ReadStock)]
    public async Task<ActionResult<IReadOnlyList<StockItemResponse>>> Items(CancellationToken cancellationToken)
    {
        return Ok(await _stock.ListItemsAsync(CompanyId, cancellationToken));
    }

    [HttpPost("items")]
    [Authorize(Policy = AuthorizationPolicies.ManageStock)]
    public async Task<ActionResult<StockItemResponse>> CreateItem(StockItemRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _stock.CreateItemAsync(CompanyId, request, cancellationToken));
    }

    [HttpPut("items/{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.ManageStock)]
    public async Task<ActionResult<StockItemResponse>> UpdateItem(Guid id, StockItemRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _stock.UpdateItemAsync(CompanyId, id, request, cancellationToken));
    }

    [HttpPost("movements")]
    [Authorize(Policy = AuthorizationPolicies.ManageStock)]
    public async Task<ActionResult<StockMovementResponse>> Movement(StockMovementRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _stock.CreateMovementAsync(CompanyId, UserId, request, cancellationToken));
    }

    [HttpGet("low-stock")]
    [Authorize(Policy = AuthorizationPolicies.ReadStock)]
    public async Task<ActionResult<IReadOnlyList<StockItemResponse>>> LowStock(CancellationToken cancellationToken)
    {
        return Ok(await _stock.LowStockAsync(CompanyId, cancellationToken));
    }
}

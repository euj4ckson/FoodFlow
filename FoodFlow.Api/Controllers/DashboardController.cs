using FoodFlow.Api.Security;
using FoodFlow.Application.Abstractions;
using FoodFlow.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlow.Api.Controllers;

[Route("api/dashboard")]
[Authorize(Policy = AuthorizationPolicies.ViewDashboard)]
public sealed class DashboardController : ApiControllerBase
{
    private readonly IDashboardService _dashboard;

    public DashboardController(IDashboardService dashboard, ICurrentUserContext currentUser) : base(currentUser)
    {
        _dashboard = dashboard;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<DashboardSummaryResponse>> Summary(CancellationToken cancellationToken)
    {
        return Ok(await _dashboard.SummaryAsync(CompanyId, cancellationToken));
    }

    [HttpGet("sales-by-period")]
    public async Task<ActionResult<IReadOnlyList<SalesByPeriodResponse>>> SalesByPeriod([FromQuery] DateTime? start, [FromQuery] DateTime? end, CancellationToken cancellationToken)
    {
        return Ok(await _dashboard.SalesByPeriodAsync(CompanyId, start, end, cancellationToken));
    }

    [HttpGet("orders-by-status")]
    public async Task<ActionResult<IReadOnlyList<OrdersByStatusResponse>>> OrdersByStatus(CancellationToken cancellationToken)
    {
        return Ok(await _dashboard.OrdersByStatusAsync(CompanyId, cancellationToken));
    }

    [HttpGet("top-products")]
    public async Task<ActionResult<IReadOnlyList<TopProductResponse>>> TopProducts(CancellationToken cancellationToken)
    {
        return Ok(await _dashboard.TopProductsAsync(CompanyId, cancellationToken));
    }

    [HttpGet("payment-methods")]
    public async Task<ActionResult<IReadOnlyList<PaymentMethodSummaryResponse>>> PaymentMethods(CancellationToken cancellationToken)
    {
        return Ok(await _dashboard.PaymentMethodsAsync(CompanyId, cancellationToken));
    }
}

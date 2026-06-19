using FoodFlow.Api.Security;
using FoodFlow.Application.Abstractions;
using FoodFlow.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlow.Api.Controllers;

[Route("api/products")]
public sealed class ProductsController : ApiControllerBase
{
    private readonly ICatalogService _catalog;

    public ProductsController(ICatalogService catalog, ICurrentUserContext currentUser) : base(currentUser)
    {
        _catalog = catalog;
    }

    [HttpGet]
    [Authorize(Policy = AuthorizationPolicies.ReadCatalog)]
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> List(CancellationToken cancellationToken)
    {
        return Ok(await _catalog.ListProductsAsync(CompanyId, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.ReadCatalog)]
    public async Task<ActionResult<ProductResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _catalog.GetProductAsync(CompanyId, id, cancellationToken));
    }

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.ManageCatalog)]
    public async Task<ActionResult<ProductResponse>> Create(ProductRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _catalog.CreateProductAsync(CompanyId, request, cancellationToken));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.ManageCatalog)]
    public async Task<ActionResult<ProductResponse>> Update(Guid id, ProductRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _catalog.UpdateProductAsync(CompanyId, id, request, cancellationToken));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.ManageCatalog)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _catalog.DeleteProductAsync(CompanyId, id, cancellationToken);
        return NoContent();
    }

    [HttpPatch("{id:guid}/availability")]
    [Authorize(Policy = AuthorizationPolicies.ManageCatalog)]
    public async Task<ActionResult<ProductResponse>> Availability(Guid id, AvailabilityRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _catalog.SetProductAvailabilityAsync(CompanyId, id, request, cancellationToken));
    }
}

using FoodFlow.Api.Security;
using FoodFlow.Application.Abstractions;
using FoodFlow.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlow.Api.Controllers;

[Route("api/additional-items")]
public sealed class AdditionalItemsController : ApiControllerBase
{
    private readonly ICatalogService _catalog;

    public AdditionalItemsController(ICatalogService catalog, ICurrentUserContext currentUser) : base(currentUser)
    {
        _catalog = catalog;
    }

    [HttpGet]
    [Authorize(Policy = AuthorizationPolicies.ReadCatalog)]
    public async Task<ActionResult<IReadOnlyList<AdditionalItemResponse>>> List(CancellationToken cancellationToken)
    {
        return Ok(await _catalog.ListAdditionalItemsAsync(CompanyId, cancellationToken));
    }

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.ManageCatalog)]
    public async Task<ActionResult<AdditionalItemResponse>> Create(AdditionalItemRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _catalog.CreateAdditionalItemAsync(CompanyId, request, cancellationToken));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.ManageCatalog)]
    public async Task<ActionResult<AdditionalItemResponse>> Update(Guid id, AdditionalItemRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _catalog.UpdateAdditionalItemAsync(CompanyId, id, request, cancellationToken));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.ManageCatalog)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _catalog.DeleteAdditionalItemAsync(CompanyId, id, cancellationToken);
        return NoContent();
    }
}

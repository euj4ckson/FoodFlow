using FoodFlow.Api.Security;
using FoodFlow.Application.Abstractions;
using FoodFlow.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlow.Api.Controllers;

[Route("api/categories")]
public sealed class CategoriesController : ApiControllerBase
{
    private readonly ICatalogService _catalog;

    public CategoriesController(ICatalogService catalog, ICurrentUserContext currentUser) : base(currentUser)
    {
        _catalog = catalog;
    }

    [HttpGet]
    [Authorize(Policy = AuthorizationPolicies.ReadCatalog)]
    public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> List(CancellationToken cancellationToken)
    {
        return Ok(await _catalog.ListCategoriesAsync(CompanyId, cancellationToken));
    }

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.ManageCatalog)]
    public async Task<ActionResult<CategoryResponse>> Create(CategoryRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _catalog.CreateCategoryAsync(CompanyId, request, cancellationToken));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.ManageCatalog)]
    public async Task<ActionResult<CategoryResponse>> Update(Guid id, CategoryRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _catalog.UpdateCategoryAsync(CompanyId, id, request, cancellationToken));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.ManageCatalog)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _catalog.DeleteCategoryAsync(CompanyId, id, cancellationToken);
        return NoContent();
    }
}

using FoodFlow.Api.Security;
using FoodFlow.Application.Abstractions;
using FoodFlow.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlow.Api.Controllers;

[Route("api/customers")]
[Authorize(Policy = AuthorizationPolicies.ManageCustomers)]
public sealed class CustomersController : ApiControllerBase
{
    private readonly ICustomerService _customers;

    public CustomersController(ICustomerService customers, ICurrentUserContext currentUser) : base(currentUser)
    {
        _customers = customers;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomerResponse>>> List(CancellationToken cancellationToken)
    {
        return Ok(await _customers.ListAsync(CompanyId, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CustomerResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _customers.GetAsync(CompanyId, id, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<CustomerResponse>> Create(CustomerRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _customers.CreateAsync(CompanyId, request, cancellationToken));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CustomerResponse>> Update(Guid id, CustomerRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _customers.UpdateAsync(CompanyId, id, request, cancellationToken));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _customers.DeleteAsync(CompanyId, id, cancellationToken);
        return NoContent();
    }
}

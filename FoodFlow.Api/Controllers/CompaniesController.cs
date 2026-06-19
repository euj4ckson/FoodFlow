using FoodFlow.Api.Security;
using FoodFlow.Application.Abstractions;
using FoodFlow.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlow.Api.Controllers;

[Route("api/companies")]
public sealed class CompaniesController : ApiControllerBase
{
    private readonly ICompanyService _companies;

    public CompaniesController(ICompanyService companies, ICurrentUserContext currentUser) : base(currentUser)
    {
        _companies = companies;
    }

    [HttpGet("current")]
    public async Task<ActionResult<CompanyResponse>> Current(CancellationToken cancellationToken)
    {
        return Ok(await _companies.GetCurrentAsync(CompanyId, cancellationToken));
    }

    [HttpPut("current")]
    [Authorize(Policy = AuthorizationPolicies.ManageCompany)]
    public async Task<ActionResult<CompanyResponse>> Update(UpdateCompanyRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _companies.UpdateCurrentAsync(CompanyId, request, cancellationToken));
    }
}

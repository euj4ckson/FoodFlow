using FoodFlow.Api.Security;
using FoodFlow.Application.Abstractions;
using FoodFlow.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlow.Api.Controllers;

[Route("api/integrations")]
[Authorize(Policy = AuthorizationPolicies.ManageIntegrations)]
public sealed class IntegrationsController : ApiControllerBase
{
    private readonly IIntegrationAppService _integrations;

    public IntegrationsController(IIntegrationAppService integrations, ICurrentUserContext currentUser) : base(currentUser)
    {
        _integrations = integrations;
    }

    [HttpPost("fake-order")]
    public async Task<ActionResult<FakeMarketplaceEventResponse>> GenerateFakeOrder(CancellationToken cancellationToken)
    {
        return Ok(await _integrations.GenerateFakeOrderAsync(CompanyId, cancellationToken));
    }

    [HttpPost("sync")]
    public async Task<ActionResult<IntegrationSyncResultResponse>> Sync(CancellationToken cancellationToken)
    {
        return Ok(await _integrations.SyncMarketplaceAsync(CompanyId, cancellationToken));
    }

    [HttpGet("logs")]
    public async Task<ActionResult<IReadOnlyList<IntegrationLogResponse>>> Logs(CancellationToken cancellationToken)
    {
        return Ok(await _integrations.GetLogsAsync(CompanyId, cancellationToken));
    }
}

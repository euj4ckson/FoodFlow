using FoodFlow.Api.Security;
using FoodFlow.Application.Abstractions;
using FoodFlow.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlow.Api.Controllers;

[Route("api/users")]
[Authorize(Policy = AuthorizationPolicies.ManageUsers)]
public sealed class UsersController : ApiControllerBase
{
    private readonly IUserService _users;

    public UsersController(IUserService users, ICurrentUserContext currentUser) : base(currentUser)
    {
        _users = users;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> List(CancellationToken cancellationToken)
    {
        return Ok(await _users.ListAsync(CompanyId, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<UserResponse>> Create(CreateUserRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _users.CreateAsync(CompanyId, request, cancellationToken));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UserResponse>> Update(Guid id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _users.UpdateAsync(CompanyId, id, request, cancellationToken));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _users.DeleteAsync(CompanyId, id, cancellationToken);
        return NoContent();
    }
}

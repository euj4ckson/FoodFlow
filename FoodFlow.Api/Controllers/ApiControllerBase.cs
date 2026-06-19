using FoodFlow.Application.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlow.Api.Controllers;

[ApiController]
[Authorize]
public abstract class ApiControllerBase : ControllerBase
{
    private readonly ICurrentUserContext _currentUser;

    protected ApiControllerBase(ICurrentUserContext currentUser)
    {
        _currentUser = currentUser;
    }

    protected Guid CompanyId => _currentUser.RequireCompanyId();
    protected Guid UserId => _currentUser.RequireUserId();
}

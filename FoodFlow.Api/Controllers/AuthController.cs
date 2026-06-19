using FoodFlow.Application.Abstractions;
using FoodFlow.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlow.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly ICurrentUserContext _currentUser;

    public AuthController(IAuthService auth, ICurrentUserContext currentUser)
    {
        _auth = auth;
        _currentUser = currentUser;
    }

    [HttpPost("register-company")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> RegisterCompany(RegisterCompanyRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _auth.RegisterCompanyAsync(request, cancellationToken));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _auth.LoginAsync(request, cancellationToken));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<MeResponse>> Me(CancellationToken cancellationToken)
    {
        return Ok(await _auth.MeAsync(_currentUser.RequireUserId(), cancellationToken));
    }
}

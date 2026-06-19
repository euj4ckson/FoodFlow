using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FoodFlow.Application.Abstractions;
using FoodFlow.Application.Common;
using FoodFlow.Application.DTOs;
using FoodFlow.Application.Mapping;
using FoodFlow.Domain.Entities;
using FoodFlow.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FoodFlow.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly IFoodFlowDbContext _db;
    private readonly JwtOptions _jwtOptions;
    private readonly ILogger<AuthService> _logger;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public AuthService(IFoodFlowDbContext db, IOptions<JwtOptions> jwtOptions, ILogger<AuthService> logger)
    {
        _db = db;
        _jwtOptions = jwtOptions.Value;
        _logger = logger;
    }

    public async Task<AuthResponse> RegisterCompanyAsync(RegisterCompanyRequest request, CancellationToken cancellationToken = default)
    {
        var adminEmail = NormalizeEmail(request.AdminEmail);
        if (await _db.Users.AsNoTracking().AnyAsync(user => user.Email == adminEmail, cancellationToken))
        {
            throw new BusinessRuleException("Ja existe usuario com este e-mail.");
        }

        var company = new Company
        {
            Name = request.Name.Trim(),
            Document = request.Document.Trim(),
            Phone = request.Phone?.Trim(),
            Email = NormalizeEmail(request.Email)
        };

        var user = new User
        {
            CompanyId = company.Id,
            Name = request.AdminName.Trim(),
            Email = adminEmail,
            Role = UserRole.Admin,
            IsActive = true
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.AdminPassword);

        _db.Companies.Add(company);
        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Empresa registrada. CompanyId: {CompanyId}. AdminUserId: {UserId}", company.Id, user.Id);
        return BuildAuthResponse(user, company);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var email = NormalizeEmail(request.Email);
        var user = await _db.Users
            .AsNoTracking()
            .Include(item => item.Company)
            .FirstOrDefaultAsync(item => item.Email == email, cancellationToken);

        if (user is null || !user.IsActive || user.Company is null || !user.Company.IsActive)
        {
            _logger.LogWarning("Tentativa de login recusada para {Email}. Motivo: usuario ou empresa inativa/inexistente.", email);
            throw new UnauthorizedAccessException("Credenciais invalidas.");
        }

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Tentativa de login recusada para {Email}. Motivo: senha invalida.", email);
            throw new UnauthorizedAccessException("Credenciais invalidas.");
        }

        _logger.LogInformation("Login realizado. UserId: {UserId}. CompanyId: {CompanyId}", user.Id, user.CompanyId);
        return BuildAuthResponse(user, user.Company);
    }

    public async Task<MeResponse> MeAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users
            .AsNoTracking()
            .Include(item => item.Company)
            .FirstOrDefaultAsync(item => item.Id == userId, cancellationToken)
            ?? throw new NotFoundException("Usuario nao encontrado.");

        if (user.Company is null)
        {
            throw new NotFoundException("Empresa nao encontrada.");
        }

        if (!user.IsActive || !user.Company.IsActive)
        {
            throw new UnauthorizedAccessException("Usuario ou empresa inativos.");
        }

        return new MeResponse(user.ToResponse(), user.Company.ToResponse());
    }

    private AuthResponse BuildAuthResponse(User user, Company company)
    {
        var keyBytes = Encoding.UTF8.GetBytes(_jwtOptions.Key);
        if (keyBytes.Length < 32)
        {
            throw new InvalidOperationException("Jwt:Key deve ter pelo menos 32 bytes.");
        }

        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiresInMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.ToString()),
            new("company_id", user.CompanyId.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256));

        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), expiresAt, user.ToResponse(), company.ToResponse());
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}

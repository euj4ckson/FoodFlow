using FoodFlow.Application.Abstractions;
using FoodFlow.Application.Common;
using FoodFlow.Application.DTOs;
using FoodFlow.Application.Mapping;
using FoodFlow.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FoodFlow.Application.Services;

public sealed class UserService : IUserService
{
    private readonly IFoodFlowDbContext _db;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public UserService(IFoodFlowDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<UserResponse>> ListAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _db.Users
            .AsNoTracking()
            .Where(user => user.CompanyId == companyId)
            .OrderBy(user => user.Name)
            .Select(user => user.ToResponse())
            .ToListAsync(cancellationToken);
    }

    public async Task<UserResponse> CreateAsync(Guid companyId, CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AsNoTracking().AnyAsync(user => user.Email == email, cancellationToken))
        {
            throw new BusinessRuleException("Ja existe usuario com este e-mail.");
        }

        var user = new User
        {
            CompanyId = companyId,
            Name = request.Name.Trim(),
            Email = email,
            Role = request.Role,
            IsActive = request.IsActive
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);
        return user.ToResponse();
    }

    public async Task<UserResponse> UpdateAsync(Guid companyId, Guid id, UpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId, cancellationToken)
            ?? throw new NotFoundException("Usuario nao encontrado.");

        var email = request.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AsNoTracking().AnyAsync(item => item.Email == email && item.Id != id, cancellationToken))
        {
            throw new BusinessRuleException("Ja existe usuario com este e-mail.");
        }

        user.Name = request.Name.Trim();
        user.Email = email;
        user.Role = request.Role;
        user.IsActive = request.IsActive;
        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
        }

        await _db.SaveChangesAsync(cancellationToken);
        return user.ToResponse();
    }

    public async Task DeleteAsync(Guid companyId, Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId, cancellationToken)
            ?? throw new NotFoundException("Usuario nao encontrado.");

        user.IsActive = false;
        await _db.SaveChangesAsync(cancellationToken);
    }
}

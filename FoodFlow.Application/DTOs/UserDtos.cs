using FoodFlow.Domain.Enums;

namespace FoodFlow.Application.DTOs;

public record UserResponse(Guid Id, Guid CompanyId, string Name, string Email, UserRole Role, bool IsActive, DateTime CreatedAt);

public record CreateUserRequest(string Name, string Email, string Password, UserRole Role, bool IsActive);

public record UpdateUserRequest(string Name, string Email, string? Password, UserRole Role, bool IsActive);

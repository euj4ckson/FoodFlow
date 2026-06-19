namespace FoodFlow.Application.DTOs;

public record RegisterCompanyRequest(
    string Name,
    string Document,
    string? Phone,
    string Email,
    string AdminName,
    string AdminEmail,
    string AdminPassword);

public record LoginRequest(string Email, string Password);

public record AuthResponse(string AccessToken, DateTime ExpiresAt, UserResponse User, CompanyResponse Company);

public record MeResponse(UserResponse User, CompanyResponse Company);

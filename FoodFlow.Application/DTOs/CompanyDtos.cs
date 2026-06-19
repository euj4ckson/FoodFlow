namespace FoodFlow.Application.DTOs;

public record CompanyResponse(Guid Id, string Name, string Document, string? Phone, string Email, DateTime CreatedAt, bool IsActive);

public record UpdateCompanyRequest(string Name, string Document, string? Phone, string Email, bool IsActive);

namespace FoodFlow.Application.DTOs;

public record CategoryRequest(string Name, string? Description, bool IsActive, int DisplayOrder);

public record CategoryResponse(Guid Id, Guid CompanyId, string Name, string? Description, bool IsActive, int DisplayOrder);

public record ProductRequest(
    Guid CategoryId,
    string Name,
    string? Description,
    decimal Price,
    int PreparationTimeInMinutes,
    bool IsAvailable,
    string? ImageUrl);

public record AvailabilityRequest(bool IsAvailable);

public record ProductResponse(
    Guid Id,
    Guid CompanyId,
    Guid CategoryId,
    string? CategoryName,
    string Name,
    string? Description,
    decimal Price,
    int PreparationTimeInMinutes,
    bool IsAvailable,
    string? ImageUrl,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record AdditionalItemRequest(string Name, string? Description, decimal Price, bool IsAvailable);

public record AdditionalItemResponse(Guid Id, Guid CompanyId, string Name, string? Description, decimal Price, bool IsAvailable);

namespace FoodFlow.Application.DTOs;

public record CustomerAddressRequest(
    string Street,
    string Number,
    string? Complement,
    string Neighborhood,
    string City,
    string State,
    string ZipCode,
    string? Reference);

public record CustomerRequest(string Name, string Phone, string? Email, List<CustomerAddressRequest> Addresses);

public record CustomerAddressResponse(
    Guid Id,
    Guid CustomerId,
    string Street,
    string Number,
    string? Complement,
    string Neighborhood,
    string City,
    string State,
    string ZipCode,
    string? Reference);

public record CustomerResponse(Guid Id, Guid CompanyId, string Name, string Phone, string? Email, DateTime CreatedAt, IReadOnlyList<CustomerAddressResponse> Addresses);

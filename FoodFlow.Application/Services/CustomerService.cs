using FoodFlow.Application.Abstractions;
using FoodFlow.Application.Common;
using FoodFlow.Application.DTOs;
using FoodFlow.Application.Mapping;
using FoodFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodFlow.Application.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly IFoodFlowDbContext _db;

    public CustomerService(IFoodFlowDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CustomerResponse>> ListAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _db.Customers
            .AsNoTracking()
            .Include(customer => customer.Addresses)
            .Where(customer => customer.CompanyId == companyId)
            .OrderBy(customer => customer.Name)
            .Select(customer => customer.ToResponse())
            .ToListAsync(cancellationToken);
    }

    public async Task<CustomerResponse> GetAsync(Guid companyId, Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await _db.Customers
            .AsNoTracking()
            .Include(item => item.Addresses)
            .FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId, cancellationToken)
            ?? throw new NotFoundException("Cliente nao encontrado.");

        return customer.ToResponse();
    }

    public async Task<CustomerResponse> CreateAsync(Guid companyId, CustomerRequest request, CancellationToken cancellationToken = default)
    {
        var customer = new Customer
        {
            CompanyId = companyId,
            Name = request.Name.Trim(),
            Phone = request.Phone.Trim(),
            Email = request.Email?.Trim().ToLowerInvariant(),
            Addresses = request.Addresses.Select(ToAddress).ToList()
        };

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync(cancellationToken);
        return await GetAsync(companyId, customer.Id, cancellationToken);
    }

    public async Task<CustomerResponse> UpdateAsync(Guid companyId, Guid id, CustomerRequest request, CancellationToken cancellationToken = default)
    {
        var customer = await _db.Customers
            .Include(item => item.Addresses)
            .FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId, cancellationToken)
            ?? throw new NotFoundException("Cliente nao encontrado.");

        customer.Name = request.Name.Trim();
        customer.Phone = request.Phone.Trim();
        customer.Email = request.Email?.Trim().ToLowerInvariant();
        customer.Addresses.Clear();
        foreach (var address in request.Addresses.Select(ToAddress))
        {
            customer.Addresses.Add(address);
        }

        await _db.SaveChangesAsync(cancellationToken);
        return await GetAsync(companyId, customer.Id, cancellationToken);
    }

    public async Task DeleteAsync(Guid companyId, Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await _db.Customers.FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId, cancellationToken)
            ?? throw new NotFoundException("Cliente nao encontrado.");

        _db.Customers.Remove(customer);
        await _db.SaveChangesAsync(cancellationToken);
    }

    private static CustomerAddress ToAddress(CustomerAddressRequest request)
    {
        return new CustomerAddress
        {
            Street = request.Street.Trim(),
            Number = request.Number.Trim(),
            Complement = request.Complement?.Trim(),
            Neighborhood = request.Neighborhood.Trim(),
            City = request.City.Trim(),
            State = request.State.Trim(),
            ZipCode = request.ZipCode.Trim(),
            Reference = request.Reference?.Trim()
        };
    }
}

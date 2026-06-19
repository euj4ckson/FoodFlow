using FoodFlow.Application.Abstractions;
using FoodFlow.Application.Common;
using FoodFlow.Application.DTOs;
using FoodFlow.Application.Mapping;
using Microsoft.EntityFrameworkCore;

namespace FoodFlow.Application.Services;

public sealed class CompanyService : ICompanyService
{
    private readonly IFoodFlowDbContext _db;

    public CompanyService(IFoodFlowDbContext db)
    {
        _db = db;
    }

    public async Task<CompanyResponse> GetCurrentAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        var company = await _db.Companies
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == companyId, cancellationToken)
            ?? throw new NotFoundException("Empresa nao encontrada.");

        return company.ToResponse();
    }

    public async Task<CompanyResponse> UpdateCurrentAsync(Guid companyId, UpdateCompanyRequest request, CancellationToken cancellationToken = default)
    {
        var company = await _db.Companies.FirstOrDefaultAsync(item => item.Id == companyId, cancellationToken)
            ?? throw new NotFoundException("Empresa nao encontrada.");

        company.Name = request.Name.Trim();
        company.Document = request.Document.Trim();
        company.Phone = request.Phone?.Trim();
        company.Email = request.Email.Trim().ToLowerInvariant();
        company.IsActive = request.IsActive;

        await _db.SaveChangesAsync(cancellationToken);
        return company.ToResponse();
    }
}

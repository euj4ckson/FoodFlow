using FoodFlow.Application.Abstractions;
using FoodFlow.Application.Common;
using FoodFlow.Application.DTOs;
using FoodFlow.Application.Mapping;
using FoodFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodFlow.Application.Services;

public sealed class CatalogService : ICatalogService
{
    private readonly IFoodFlowDbContext _db;

    public CatalogService(IFoodFlowDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CategoryResponse>> ListCategoriesAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _db.Categories
            .AsNoTracking()
            .Where(category => category.CompanyId == companyId)
            .OrderBy(category => category.DisplayOrder)
            .ThenBy(category => category.Name)
            .Select(category => category.ToResponse())
            .ToListAsync(cancellationToken);
    }

    public async Task<CategoryResponse> CreateCategoryAsync(Guid companyId, CategoryRequest request, CancellationToken cancellationToken = default)
    {
        var category = new Category
        {
            CompanyId = companyId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            IsActive = request.IsActive,
            DisplayOrder = request.DisplayOrder
        };

        _db.Categories.Add(category);
        await _db.SaveChangesAsync(cancellationToken);
        return category.ToResponse();
    }

    public async Task<CategoryResponse> UpdateCategoryAsync(Guid companyId, Guid id, CategoryRequest request, CancellationToken cancellationToken = default)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId, cancellationToken)
            ?? throw new NotFoundException("Categoria nao encontrada.");

        category.Name = request.Name.Trim();
        category.Description = request.Description?.Trim();
        category.IsActive = request.IsActive;
        category.DisplayOrder = request.DisplayOrder;

        await _db.SaveChangesAsync(cancellationToken);
        return category.ToResponse();
    }

    public async Task DeleteCategoryAsync(Guid companyId, Guid id, CancellationToken cancellationToken = default)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId, cancellationToken)
            ?? throw new NotFoundException("Categoria nao encontrada.");

        category.IsActive = false;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ProductResponse>> ListProductsAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _db.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .Where(product => product.CompanyId == companyId)
            .OrderBy(product => product.Name)
            .Select(product => product.ToResponse())
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductResponse> GetProductAsync(Guid companyId, Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _db.Products
            .AsNoTracking()
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId, cancellationToken)
            ?? throw new NotFoundException("Produto nao encontrado.");

        return product.ToResponse();
    }

    public async Task<ProductResponse> CreateProductAsync(Guid companyId, ProductRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureCategoryAsync(companyId, request.CategoryId, cancellationToken);

        var product = new Product
        {
            CompanyId = companyId,
            CategoryId = request.CategoryId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Price = request.Price,
            PreparationTimeInMinutes = request.PreparationTimeInMinutes,
            IsAvailable = request.IsAvailable,
            ImageUrl = request.ImageUrl?.Trim()
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync(cancellationToken);
        return await GetProductAsync(companyId, product.Id, cancellationToken);
    }

    public async Task<ProductResponse> UpdateProductAsync(Guid companyId, Guid id, ProductRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureCategoryAsync(companyId, request.CategoryId, cancellationToken);
        var product = await _db.Products.FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId, cancellationToken)
            ?? throw new NotFoundException("Produto nao encontrado.");

        product.CategoryId = request.CategoryId;
        product.Name = request.Name.Trim();
        product.Description = request.Description?.Trim();
        product.Price = request.Price;
        product.PreparationTimeInMinutes = request.PreparationTimeInMinutes;
        product.IsAvailable = request.IsAvailable;
        product.ImageUrl = request.ImageUrl?.Trim();
        product.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
        return await GetProductAsync(companyId, product.Id, cancellationToken);
    }

    public async Task DeleteProductAsync(Guid companyId, Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _db.Products.FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId, cancellationToken)
            ?? throw new NotFoundException("Produto nao encontrado.");

        product.IsAvailable = false;
        product.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<ProductResponse> SetProductAvailabilityAsync(Guid companyId, Guid id, AvailabilityRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _db.Products.FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId, cancellationToken)
            ?? throw new NotFoundException("Produto nao encontrado.");

        product.IsAvailable = request.IsAvailable;
        product.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return await GetProductAsync(companyId, product.Id, cancellationToken);
    }

    public async Task<IReadOnlyList<AdditionalItemResponse>> ListAdditionalItemsAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _db.AdditionalItems
            .AsNoTracking()
            .Where(item => item.CompanyId == companyId)
            .OrderBy(item => item.Name)
            .Select(item => item.ToResponse())
            .ToListAsync(cancellationToken);
    }

    public async Task<AdditionalItemResponse> CreateAdditionalItemAsync(Guid companyId, AdditionalItemRequest request, CancellationToken cancellationToken = default)
    {
        var item = new AdditionalItem
        {
            CompanyId = companyId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Price = request.Price,
            IsAvailable = request.IsAvailable
        };

        _db.AdditionalItems.Add(item);
        await _db.SaveChangesAsync(cancellationToken);
        return item.ToResponse();
    }

    public async Task<AdditionalItemResponse> UpdateAdditionalItemAsync(Guid companyId, Guid id, AdditionalItemRequest request, CancellationToken cancellationToken = default)
    {
        var item = await _db.AdditionalItems.FirstOrDefaultAsync(additional => additional.Id == id && additional.CompanyId == companyId, cancellationToken)
            ?? throw new NotFoundException("Adicional nao encontrado.");

        item.Name = request.Name.Trim();
        item.Description = request.Description?.Trim();
        item.Price = request.Price;
        item.IsAvailable = request.IsAvailable;

        await _db.SaveChangesAsync(cancellationToken);
        return item.ToResponse();
    }

    public async Task DeleteAdditionalItemAsync(Guid companyId, Guid id, CancellationToken cancellationToken = default)
    {
        var item = await _db.AdditionalItems.FirstOrDefaultAsync(additional => additional.Id == id && additional.CompanyId == companyId, cancellationToken)
            ?? throw new NotFoundException("Adicional nao encontrado.");

        item.IsAvailable = false;
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureCategoryAsync(Guid companyId, Guid categoryId, CancellationToken cancellationToken)
    {
        if (!await _db.Categories
                .AsNoTracking()
                .AnyAsync(item => item.Id == categoryId && item.CompanyId == companyId && item.IsActive, cancellationToken))
        {
            throw new BusinessRuleException("Categoria invalida para esta empresa.");
        }
    }
}

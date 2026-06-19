using FoodFlow.Application.Abstractions;
using FoodFlow.Application.Common;
using FoodFlow.Application.DTOs;
using FoodFlow.Application.Mapping;
using FoodFlow.Domain.Entities;
using FoodFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FoodFlow.Application.Services;

public sealed class StockService : IStockService
{
    private readonly IFoodFlowDbContext _db;
    private readonly ILogger<StockService> _logger;

    public StockService(IFoodFlowDbContext db, ILogger<StockService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IReadOnlyList<StockItemResponse>> ListItemsAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _db.StockItems
            .AsNoTracking()
            .Where(item => item.CompanyId == companyId)
            .OrderBy(item => item.Name)
            .Select(item => item.ToResponse())
            .ToListAsync(cancellationToken);
    }

    public async Task<StockItemResponse> CreateItemAsync(Guid companyId, StockItemRequest request, CancellationToken cancellationToken = default)
    {
        var item = new StockItem
        {
            CompanyId = companyId,
            Name = request.Name.Trim(),
            Unit = request.Unit.Trim(),
            CurrentQuantity = request.CurrentQuantity,
            MinimumQuantity = request.MinimumQuantity,
            IsActive = request.IsActive
        };

        _db.StockItems.Add(item);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Item de estoque criado. CompanyId: {CompanyId}. StockItemId: {StockItemId}", companyId, item.Id);
        return item.ToResponse();
    }

    public async Task<StockItemResponse> UpdateItemAsync(Guid companyId, Guid id, StockItemRequest request, CancellationToken cancellationToken = default)
    {
        var item = await _db.StockItems.FirstOrDefaultAsync(stock => stock.Id == id && stock.CompanyId == companyId, cancellationToken)
            ?? throw new NotFoundException("Item de estoque nao encontrado.");

        item.Name = request.Name.Trim();
        item.Unit = request.Unit.Trim();
        item.CurrentQuantity = request.CurrentQuantity;
        item.MinimumQuantity = request.MinimumQuantity;
        item.IsActive = request.IsActive;

        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Item de estoque atualizado. CompanyId: {CompanyId}. StockItemId: {StockItemId}", companyId, item.Id);
        return item.ToResponse();
    }

    public async Task<StockMovementResponse> CreateMovementAsync(Guid companyId, Guid? userId, StockMovementRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Type != StockMovementType.Adjustment && request.Quantity <= 0)
        {
            throw new BusinessRuleException("Quantidade deve ser maior que zero para entradas e saidas.");
        }

        if (request.Type == StockMovementType.Adjustment && request.Quantity < 0)
        {
            throw new BusinessRuleException("Quantidade de ajuste nao pode ser negativa.");
        }

        var item = await _db.StockItems.FirstOrDefaultAsync(stock => stock.Id == request.StockItemId && stock.CompanyId == companyId, cancellationToken)
            ?? throw new NotFoundException("Item de estoque nao encontrado.");

        switch (request.Type)
        {
            case StockMovementType.In:
                item.CurrentQuantity += request.Quantity;
                break;
            case StockMovementType.Out:
                if (item.CurrentQuantity < request.Quantity)
                {
                    throw new BusinessRuleException($"Estoque insuficiente para {item.Name}.");
                }
                item.CurrentQuantity -= request.Quantity;
                break;
            case StockMovementType.Adjustment:
                item.CurrentQuantity = request.Quantity;
                break;
        }

        var movement = new StockMovement
        {
            CompanyId = companyId,
            StockItemId = item.Id,
            Type = request.Type,
            Quantity = request.Quantity,
            Reason = request.Reason.Trim(),
            CreatedByUserId = userId,
            StockItem = item
        };

        _db.StockMovements.Add(movement);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Movimento de estoque registrado. CompanyId: {CompanyId}. StockItemId: {StockItemId}. Type: {Type}. Quantity: {Quantity}. UserId: {UserId}",
            companyId,
            item.Id,
            request.Type,
            request.Quantity,
            userId);
        return movement.ToResponse();
    }

    public async Task<IReadOnlyList<StockItemResponse>> LowStockAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _db.StockItems
            .AsNoTracking()
            .Where(item => item.CompanyId == companyId && item.IsActive && item.CurrentQuantity <= item.MinimumQuantity)
            .OrderBy(item => item.Name)
            .Select(item => item.ToResponse())
            .ToListAsync(cancellationToken);
    }
}

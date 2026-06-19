using FoodFlow.Application.Abstractions;
using FoodFlow.Application.Common;
using FoodFlow.Application.DTOs;
using FoodFlow.Application.Mapping;
using FoodFlow.Domain.Entities;
using FoodFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FoodFlow.Application.Services;

public sealed class OrderService : IOrderService
{
    private readonly IFoodFlowDbContext _db;
    private readonly IOrderNotifier _notifier;
    private readonly ILogger<OrderService> _logger;

    public OrderService(IFoodFlowDbContext db, IOrderNotifier notifier, ILogger<OrderService> logger)
    {
        _db = db;
        _notifier = notifier;
        _logger = logger;
    }

    public async Task<IReadOnlyList<OrderResponse>> ListAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await QueryOrders(companyId)
            .OrderByDescending(order => order.CreatedAt)
            .Select(order => order.ToResponse())
            .ToListAsync(cancellationToken);
    }

    public async Task<OrderResponse> GetAsync(Guid companyId, Guid id, CancellationToken cancellationToken = default)
    {
        var order = await QueryOrders(companyId)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new NotFoundException("Pedido nao encontrado.");

        return order.ToResponse();
    }

    public async Task<OrderResponse> CreateAsync(Guid companyId, Guid? userId, CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureActiveCompanyAsync(companyId, cancellationToken);
        await EnsureCustomerAsync(companyId, request.CustomerId, cancellationToken);

        var requestedItems = request.Items ?? new List<CreateOrderItemRequest>();
        var productIds = requestedItems.Select(item => item.ProductId).Distinct().ToList();
        var products = await _db.Products
            .AsNoTracking()
            .Where(product => product.CompanyId == companyId && productIds.Contains(product.Id))
            .ToDictionaryAsync(product => product.Id, cancellationToken);

        var additionalIds = requestedItems
            .SelectMany(item => item.Additionals ?? new List<CreateOrderItemAdditionalRequest>())
            .Select(item => item.AdditionalItemId)
            .Distinct()
            .ToList();

        var additionals = await _db.AdditionalItems
            .AsNoTracking()
            .Where(item => item.CompanyId == companyId && additionalIds.Contains(item.Id))
            .ToDictionaryAsync(item => item.Id, cancellationToken);

        var order = new Order
        {
            CompanyId = companyId,
            CustomerId = request.CustomerId,
            Origin = request.Origin,
            Discount = request.Discount,
            DeliveryFee = request.DeliveryFee,
            Notes = request.Notes?.Trim(),
            OrderNumber = await GenerateOrderNumberAsync(companyId, cancellationToken)
        };

        foreach (var requestedItem in requestedItems)
        {
            if (!products.TryGetValue(requestedItem.ProductId, out var product))
            {
                throw new BusinessRuleException("Produto invalido para esta empresa.");
            }

            if (!product.IsAvailable)
            {
                throw new BusinessRuleException($"Produto indisponivel: {product.Name}.");
            }

            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = requestedItem.Quantity,
                UnitPrice = product.Price,
                Notes = requestedItem.Notes?.Trim()
            };

            foreach (var requestedAdditional in requestedItem.Additionals ?? new List<CreateOrderItemAdditionalRequest>())
            {
                if (!additionals.TryGetValue(requestedAdditional.AdditionalItemId, out var additional))
                {
                    throw new BusinessRuleException("Adicional invalido para esta empresa.");
                }

                if (!additional.IsAvailable)
                {
                    throw new BusinessRuleException($"Adicional indisponivel: {additional.Name}.");
                }

                orderItem.Additionals.Add(new OrderItemAdditional
                {
                    OrderItemId = orderItem.Id,
                    AdditionalItemId = additional.Id,
                    Name = additional.Name,
                    Price = additional.Price,
                    Quantity = requestedAdditional.Quantity,
                    Total = additional.Price * requestedAdditional.Quantity * requestedItem.Quantity
                });
            }

            orderItem.Total = product.Price * requestedItem.Quantity + orderItem.Additionals.Sum(additional => additional.Total);
            order.Items.Add(orderItem);
        }

        order.RecalculateTotal();
        order.History.Add(new OrderStatusHistory
        {
            OrderId = order.Id,
            OldStatus = null,
            NewStatus = OrderStatus.Received,
            ChangedByUserId = userId,
            Notes = "Pedido recebido"
        });

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Pedido criado. CompanyId: {CompanyId}. OrderId: {OrderId}. OrderNumber: {OrderNumber}. Total: {Total}",
            companyId,
            order.Id,
            order.OrderNumber,
            order.Total);

        var response = await GetAsync(companyId, order.Id, cancellationToken);
        await _notifier.OrderCreatedAsync(companyId, response, cancellationToken);
        return response;
    }

    public async Task<OrderResponse> UpdateStatusAsync(Guid companyId, Guid id, OrderStatus status, Guid? userId, string? notes, CancellationToken cancellationToken = default)
    {
        await EnsureActiveCompanyAsync(companyId, cancellationToken);

        var order = await QueryOrders(companyId, trackChanges: true).FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new NotFoundException("Pedido nao encontrado.");

        if (order.Status == status)
        {
            return order.ToResponse();
        }

        if (!Order.CanTransition(order.Status, status))
        {
            throw new BusinessRuleException($"Transicao invalida de {order.Status} para {status}.");
        }

        if (status == OrderStatus.Accepted)
        {
            await DeductStockAsync(order, companyId, userId, cancellationToken);
        }

        var oldStatus = order.Status;
        order.ChangeStatus(status, userId, notes);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Status do pedido alterado. CompanyId: {CompanyId}. OrderId: {OrderId}. OldStatus: {OldStatus}. NewStatus: {NewStatus}. UserId: {UserId}",
            companyId,
            order.Id,
            oldStatus,
            status,
            userId);

        var response = await GetAsync(companyId, order.Id, cancellationToken);
        await _notifier.OrderStatusChangedAsync(companyId, response, cancellationToken);
        await _notifier.KitchenOrderUpdatedAsync(companyId, response, cancellationToken);
        return response;
    }

    public async Task<OrderResponse> AddPaymentAsync(Guid companyId, Guid id, AddPaymentRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Amount <= 0)
        {
            throw new BusinessRuleException("Valor do pagamento deve ser maior que zero.");
        }

        await EnsureActiveCompanyAsync(companyId, cancellationToken);

        var order = await QueryOrders(companyId, trackChanges: true).FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new NotFoundException("Pedido nao encontrado.");

        if (order.Status == OrderStatus.Cancelled)
        {
            throw new BusinessRuleException("Nao e possivel registrar pagamento em pedido cancelado.");
        }

        var payment = new Payment
        {
            OrderId = order.Id,
            Method = request.Method,
            Status = PaymentStatus.Paid,
            Amount = request.Amount,
            PaidAt = DateTime.UtcNow
        };

        order.Payments.Add(payment);
        var paidAmount = order.Payments
            .Where(item => item.Status == PaymentStatus.Paid)
            .Sum(item => item.Amount);

        order.PaymentStatus = paidAmount >= order.Total ? PaymentStatus.Paid : PaymentStatus.Pending;
        order.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Pagamento registrado. CompanyId: {CompanyId}. OrderId: {OrderId}. Method: {Method}. Amount: {Amount}. PaidAmount: {PaidAmount}. PaymentStatus: {PaymentStatus}",
            companyId,
            order.Id,
            request.Method,
            request.Amount,
            paidAmount,
            order.PaymentStatus);

        var response = await GetAsync(companyId, order.Id, cancellationToken);
        await _notifier.PaymentUpdatedAsync(companyId, response, cancellationToken);
        return response;
    }

    public Task<OrderResponse> CancelAsync(Guid companyId, Guid id, Guid? userId, string? notes, CancellationToken cancellationToken = default)
    {
        return UpdateStatusAsync(companyId, id, OrderStatus.Cancelled, userId, notes, cancellationToken);
    }

    private IQueryable<Order> QueryOrders(Guid companyId, bool trackChanges = false)
    {
        var query = _db.Orders
            .Include(order => order.Customer)
            .Include(order => order.Items)
                .ThenInclude(item => item.Additionals)
            .Include(order => order.Payments)
            .Include(order => order.History)
            .Where(order => order.CompanyId == companyId);

        return trackChanges ? query : query.AsNoTracking();
    }

    private async Task EnsureActiveCompanyAsync(Guid companyId, CancellationToken cancellationToken)
    {
        if (!await _db.Companies.AsNoTracking().AnyAsync(company => company.Id == companyId && company.IsActive, cancellationToken))
        {
            throw new BusinessRuleException("Empresa inativa ou inexistente.");
        }
    }

    private async Task EnsureCustomerAsync(Guid companyId, Guid? customerId, CancellationToken cancellationToken)
    {
        if (customerId.HasValue &&
            !await _db.Customers.AsNoTracking().AnyAsync(customer => customer.Id == customerId && customer.CompanyId == companyId, cancellationToken))
        {
            throw new BusinessRuleException("Cliente invalido para esta empresa.");
        }
    }

    private async Task<string> GenerateOrderNumberAsync(Guid companyId, CancellationToken cancellationToken)
    {
        var start = DateTime.UtcNow.Date;
        var count = await _db.Orders
            .AsNoTracking()
            .CountAsync(order => order.CompanyId == companyId && order.CreatedAt >= start, cancellationToken);
        return $"FF-{DateTime.UtcNow:yyyyMMdd}-{count + 1:0000}";
    }

    private async Task DeductStockAsync(Order order, Guid companyId, Guid? userId, CancellationToken cancellationToken)
    {
        var quantitiesByProduct = order.Items
            .GroupBy(item => item.ProductId)
            .ToDictionary(group => group.Key, group => group.Sum(item => item.Quantity));

        var productIds = quantitiesByProduct.Keys.ToList();
        var ingredients = await _db.ProductIngredients
            .Include(ingredient => ingredient.StockItem)
            .Where(ingredient => productIds.Contains(ingredient.ProductId) && ingredient.StockItem != null && ingredient.StockItem.CompanyId == companyId)
            .ToListAsync(cancellationToken);

        var requirements = ingredients
            .GroupBy(ingredient => ingredient.StockItemId)
            .Select(group => new
            {
                StockItem = group.First().StockItem!,
                Quantity = group.Sum(ingredient => ingredient.QuantityRequired * quantitiesByProduct[ingredient.ProductId])
            })
            .ToList();

        foreach (var requirement in requirements)
        {
            if (requirement.StockItem.CurrentQuantity < requirement.Quantity)
            {
                _logger.LogWarning(
                    "Estoque insuficiente ao aceitar pedido. CompanyId: {CompanyId}. OrderId: {OrderId}. StockItemId: {StockItemId}. Required: {Required}. Current: {Current}",
                    companyId,
                    order.Id,
                    requirement.StockItem.Id,
                    requirement.Quantity,
                    requirement.StockItem.CurrentQuantity);
                throw new BusinessRuleException($"Estoque insuficiente para {requirement.StockItem.Name}.");
            }
        }

        foreach (var requirement in requirements)
        {
            requirement.StockItem.CurrentQuantity -= requirement.Quantity;
            _db.StockMovements.Add(new StockMovement
            {
                CompanyId = companyId,
                StockItemId = requirement.StockItem.Id,
                Type = StockMovementType.Out,
                Quantity = requirement.Quantity,
                Reason = $"Baixa automatica do pedido {order.OrderNumber}",
                CreatedByUserId = userId
            });

            _logger.LogInformation(
                "Estoque baixado automaticamente. CompanyId: {CompanyId}. OrderId: {OrderId}. StockItemId: {StockItemId}. Quantity: {Quantity}",
                companyId,
                order.Id,
                requirement.StockItem.Id,
                requirement.Quantity);
        }
    }
}

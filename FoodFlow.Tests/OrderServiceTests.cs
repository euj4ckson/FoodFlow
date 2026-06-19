using FoodFlow.Application.Abstractions;
using FoodFlow.Application.Common;
using FoodFlow.Application.DTOs;
using FoodFlow.Application.Services;
using FoodFlow.Domain.Entities;
using FoodFlow.Domain.Enums;
using FoodFlow.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace FoodFlow.Tests;

public sealed class OrderServiceTests
{
    [Fact]
    public async Task CreateOrder_CalculatesTotalWithAdditionalsDiscountAndDeliveryFee()
    {
        await using var db = CreateDb();
        var fixture = await SeedCatalogAsync(db);
        var service = CreateOrderService(db);

        var order = await service.CreateAsync(
            fixture.CompanyId,
            fixture.UserId,
            new CreateOrderRequest(
                null,
                OrderOrigin.Counter,
                Discount: 1,
                DeliveryFee: 5,
                Notes: null,
                Items:
                [
                    new CreateOrderItemRequest(
                        fixture.ProductId,
                        2,
                        null,
                        [new CreateOrderItemAdditionalRequest(fixture.AdditionalItemId, 1)])
                ]));

        Assert.Equal(24m, order.Subtotal);
        Assert.Equal(28m, order.Total);
    }

    [Fact]
    public async Task UpdateStatus_BlocksInvalidTransition()
    {
        await using var db = CreateDb();
        var fixture = await SeedCatalogAsync(db);
        var service = CreateOrderService(db);
        var order = await CreateSimpleOrderAsync(service, fixture);
        db.ChangeTracker.Clear();

        await service.UpdateStatusAsync(fixture.CompanyId, order.Id, OrderStatus.Accepted, fixture.UserId, null);
        db.ChangeTracker.Clear();

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.UpdateStatusAsync(fixture.CompanyId, order.Id, OrderStatus.Delivered, fixture.UserId, null));
    }

    [Fact]
    public async Task AcceptOrder_DeductsProductIngredientsFromStock()
    {
        await using var db = CreateDb();
        var fixture = await SeedCatalogAsync(db, currentStock: 20);
        var service = CreateOrderService(db);
        var order = await CreateSimpleOrderAsync(service, fixture, quantity: 2);
        db.ChangeTracker.Clear();

        await service.UpdateStatusAsync(fixture.CompanyId, order.Id, OrderStatus.Accepted, fixture.UserId, null);
        db.ChangeTracker.Clear();

        var stock = await db.StockItems.SingleAsync(item => item.Id == fixture.StockItemId);
        var movement = await db.StockMovements.SingleAsync(item => item.StockItemId == fixture.StockItemId);

        Assert.Equal(14m, stock.CurrentQuantity);
        Assert.Equal(StockMovementType.Out, movement.Type);
        Assert.Equal(6m, movement.Quantity);
    }

    [Fact]
    public async Task AddPayment_MarksOrderAsPaidWhenPaidAmountCoversTotal()
    {
        await using var db = CreateDb();
        var fixture = await SeedCatalogAsync(db);
        var service = CreateOrderService(db);
        var order = await CreateSimpleOrderAsync(service, fixture);
        db.ChangeTracker.Clear();

        var partiallyPaid = await service.AddPaymentAsync(fixture.CompanyId, order.Id, new AddPaymentRequest(PaymentMethod.Pix, 5));
        db.ChangeTracker.Clear();
        var fullyPaid = await service.AddPaymentAsync(fixture.CompanyId, order.Id, new AddPaymentRequest(PaymentMethod.Cash, 5));

        Assert.Equal(PaymentStatus.Pending, partiallyPaid.PaymentStatus);
        Assert.Equal(PaymentStatus.Paid, fullyPaid.PaymentStatus);
    }

    [Fact]
    public async Task GetOrder_DoesNotReturnOrderFromAnotherCompany()
    {
        await using var db = CreateDb();
        var firstCompany = await SeedCatalogAsync(db);
        var secondCompany = await SeedCatalogAsync(db);
        var service = CreateOrderService(db);
        var order = await CreateSimpleOrderAsync(service, firstCompany);
        db.ChangeTracker.Clear();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.GetAsync(secondCompany.CompanyId, order.Id));
    }

    [Fact]
    public async Task CreateOrder_BlocksProductFromAnotherCompany()
    {
        await using var db = CreateDb();
        var firstCompany = await SeedCatalogAsync(db);
        var secondCompany = await SeedCatalogAsync(db);
        var service = CreateOrderService(db);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.CreateAsync(
                secondCompany.CompanyId,
                secondCompany.UserId,
                new CreateOrderRequest(
                    null,
                    OrderOrigin.Counter,
                    Discount: 0,
                    DeliveryFee: 0,
                    Notes: null,
                    Items: [new CreateOrderItemRequest(firstCompany.ProductId, 1, null, [])])));
    }

    [Fact]
    public async Task UpdateStatus_DoesNotChangeOrderFromAnotherCompany()
    {
        await using var db = CreateDb();
        var firstCompany = await SeedCatalogAsync(db);
        var secondCompany = await SeedCatalogAsync(db);
        var service = CreateOrderService(db);
        var order = await CreateSimpleOrderAsync(service, firstCompany);
        db.ChangeTracker.Clear();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.UpdateStatusAsync(secondCompany.CompanyId, order.Id, OrderStatus.Accepted, secondCompany.UserId, null));

        var unchanged = await service.GetAsync(firstCompany.CompanyId, order.Id);
        Assert.Equal(OrderStatus.Received, unchanged.Status);
    }

    private static FoodFlowDbContext CreateDb()
    {
        var connection = new SqliteConnection("Filename=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<FoodFlowDbContext>()
            .UseSqlite(connection)
            .Options;

        var db = new FoodFlowDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }

    private static IOrderService CreateOrderService(FoodFlowDbContext db)
    {
        return new OrderService(db, new NoopOrderNotifier(), NullLogger<OrderService>.Instance);
    }

    private static async Task<OrderResponse> CreateSimpleOrderAsync(IOrderService service, TestFixture fixture, int quantity = 1)
    {
        return await service.CreateAsync(
            fixture.CompanyId,
            fixture.UserId,
            new CreateOrderRequest(
                null,
                OrderOrigin.Counter,
                Discount: 0,
                DeliveryFee: 0,
                Notes: null,
                Items: [new CreateOrderItemRequest(fixture.ProductId, quantity, null, [])]));
    }

    private static async Task<TestFixture> SeedCatalogAsync(FoodFlowDbContext db, decimal currentStock = 50)
    {
        var company = new Company { Name = "Test Company", Document = Guid.NewGuid().ToString("N")[..14], Email = "test@foodflow.local" };
        var user = new User { CompanyId = company.Id, Name = "Admin", Email = $"admin-{Guid.NewGuid():N}@foodflow.local", Role = UserRole.Admin, PasswordHash = "hash" };
        var category = new Category { CompanyId = company.Id, Name = "Test", IsActive = true };
        var product = new Product { CompanyId = company.Id, CategoryId = category.Id, Name = "X-Test", Price = 10, IsAvailable = true };
        var additional = new AdditionalItem { CompanyId = company.Id, Name = "Extra", Price = 2, IsAvailable = true };
        var stock = new StockItem { CompanyId = company.Id, Name = "Ingredient", Unit = "un", CurrentQuantity = currentStock, MinimumQuantity = 5, IsActive = true };
        var ingredient = new ProductIngredient { ProductId = product.Id, StockItemId = stock.Id, QuantityRequired = 3 };

        db.Companies.Add(company);
        db.Users.Add(user);
        db.Categories.Add(category);
        db.Products.Add(product);
        db.AdditionalItems.Add(additional);
        db.StockItems.Add(stock);
        db.ProductIngredients.Add(ingredient);
        await db.SaveChangesAsync();

        return new TestFixture(company.Id, user.Id, product.Id, additional.Id, stock.Id);
    }

    private sealed record TestFixture(Guid CompanyId, Guid UserId, Guid ProductId, Guid AdditionalItemId, Guid StockItemId);

    private sealed class NoopOrderNotifier : IOrderNotifier
    {
        public Task OrderCreatedAsync(Guid companyId, OrderResponse order, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task OrderStatusChangedAsync(Guid companyId, OrderResponse order, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task PaymentUpdatedAsync(Guid companyId, OrderResponse order, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task KitchenOrderUpdatedAsync(Guid companyId, OrderResponse order, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}

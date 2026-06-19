using FoodFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodFlow.Application.Abstractions;

public interface IFoodFlowDbContext
{
    DbSet<Company> Companies { get; }
    DbSet<User> Users { get; }
    DbSet<Category> Categories { get; }
    DbSet<Product> Products { get; }
    DbSet<AdditionalItem> AdditionalItems { get; }
    DbSet<Customer> Customers { get; }
    DbSet<CustomerAddress> CustomerAddresses { get; }
    DbSet<Order> Orders { get; }
    DbSet<OrderItem> OrderItems { get; }
    DbSet<OrderItemAdditional> OrderItemAdditionals { get; }
    DbSet<Payment> Payments { get; }
    DbSet<OrderStatusHistory> OrderStatusHistory { get; }
    DbSet<StockItem> StockItems { get; }
    DbSet<StockMovement> StockMovements { get; }
    DbSet<ProductIngredient> ProductIngredients { get; }
    DbSet<MarketplaceOrder> MarketplaceOrders { get; }
    DbSet<IntegrationEvent> IntegrationEvents { get; }
    DbSet<IntegrationLog> IntegrationLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

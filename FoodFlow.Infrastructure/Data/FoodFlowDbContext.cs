using FoodFlow.Application.Abstractions;
using FoodFlow.Domain.Entities;
using FoodFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodFlow.Infrastructure.Data;

public sealed class FoodFlowDbContext : DbContext, IFoodFlowDbContext
{
    public FoodFlowDbContext(DbContextOptions<FoodFlowDbContext> options) : base(options)
    {
    }

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<AdditionalItem> AdditionalItems => Set<AdditionalItem>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerAddress> CustomerAddresses => Set<CustomerAddress>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderItemAdditional> OrderItemAdditionals => Set<OrderItemAdditional>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<OrderStatusHistory> OrderStatusHistory => Set<OrderStatusHistory>();
    public DbSet<StockItem> StockItems => Set<StockItem>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<ProductIngredient> ProductIngredients => Set<ProductIngredient>();
    public DbSet<MarketplaceOrder> MarketplaceOrders => Set<MarketplaceOrder>();
    public DbSet<IntegrationEvent> IntegrationEvents => Set<IntegrationEvent>();
    public DbSet<IntegrationLog> IntegrationLogs => Set<IntegrationLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureCompany(modelBuilder.Entity<Company>());
        ConfigureUser(modelBuilder.Entity<User>());
        ConfigureCategory(modelBuilder.Entity<Category>());
        ConfigureProduct(modelBuilder.Entity<Product>());
        ConfigureAdditionalItem(modelBuilder.Entity<AdditionalItem>());
        ConfigureCustomer(modelBuilder.Entity<Customer>());
        ConfigureCustomerAddress(modelBuilder.Entity<CustomerAddress>());
        ConfigureOrder(modelBuilder.Entity<Order>());
        ConfigureOrderItem(modelBuilder.Entity<OrderItem>());
        ConfigureOrderItemAdditional(modelBuilder.Entity<OrderItemAdditional>());
        ConfigurePayment(modelBuilder.Entity<Payment>());
        ConfigureOrderStatusHistory(modelBuilder.Entity<OrderStatusHistory>());
        ConfigureStockItem(modelBuilder.Entity<StockItem>());
        ConfigureStockMovement(modelBuilder.Entity<StockMovement>());
        ConfigureProductIngredient(modelBuilder.Entity<ProductIngredient>());
        ConfigureMarketplaceOrder(modelBuilder.Entity<MarketplaceOrder>());
        ConfigureIntegrationEvent(modelBuilder.Entity<IntegrationEvent>());
        ConfigureIntegrationLog(modelBuilder.Entity<IntegrationLog>());

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var idProperty = entityType.FindProperty("Id");
            if (idProperty?.ClrType == typeof(Guid))
            {
                idProperty.ValueGenerated = ValueGenerated.Never;
            }
        }
    }

    private static void ConfigureCompany(EntityTypeBuilder<Company> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.Name).IsRequired().HasMaxLength(160);
        entity.Property(item => item.Document).IsRequired().HasMaxLength(30);
        entity.Property(item => item.Phone).HasMaxLength(40);
        entity.Property(item => item.Email).IsRequired().HasMaxLength(160);
        entity.HasIndex(item => item.Document).IsUnique();
    }

    private static void ConfigureUser(EntityTypeBuilder<User> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.Name).IsRequired().HasMaxLength(160);
        entity.Property(item => item.Email).IsRequired().HasMaxLength(160);
        entity.Property(item => item.PasswordHash).IsRequired().HasMaxLength(600);
        entity.Property(item => item.Role).HasConversion<string>().HasMaxLength(40);
        entity.HasIndex(item => item.Email).IsUnique();
        entity.HasOne(item => item.Company)
            .WithMany(company => company.Users)
            .HasForeignKey(item => item.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureCategory(EntityTypeBuilder<Category> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.Name).IsRequired().HasMaxLength(120);
        entity.Property(item => item.Description).HasMaxLength(500);
        entity.HasIndex(item => new { item.CompanyId, item.Name }).IsUnique();
        entity.HasOne(item => item.Company)
            .WithMany(company => company.Categories)
            .HasForeignKey(item => item.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureProduct(EntityTypeBuilder<Product> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.Name).IsRequired().HasMaxLength(160);
        entity.Property(item => item.Description).HasMaxLength(800);
        entity.Property(item => item.ImageUrl).HasMaxLength(600);
        Money(entity.Property(item => item.Price));
        entity.HasOne(item => item.Company)
            .WithMany(company => company.Products)
            .HasForeignKey(item => item.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(item => item.Category)
            .WithMany(category => category.Products)
            .HasForeignKey(item => item.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureAdditionalItem(EntityTypeBuilder<AdditionalItem> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.Name).IsRequired().HasMaxLength(160);
        entity.Property(item => item.Description).HasMaxLength(500);
        Money(entity.Property(item => item.Price));
        entity.HasOne(item => item.Company)
            .WithMany(company => company.AdditionalItems)
            .HasForeignKey(item => item.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureCustomer(EntityTypeBuilder<Customer> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.Name).IsRequired().HasMaxLength(160);
        entity.Property(item => item.Phone).IsRequired().HasMaxLength(40);
        entity.Property(item => item.Email).HasMaxLength(160);
        entity.HasOne(item => item.Company)
            .WithMany(company => company.Customers)
            .HasForeignKey(item => item.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureCustomerAddress(EntityTypeBuilder<CustomerAddress> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.Street).IsRequired().HasMaxLength(160);
        entity.Property(item => item.Number).IsRequired().HasMaxLength(30);
        entity.Property(item => item.Complement).HasMaxLength(120);
        entity.Property(item => item.Neighborhood).IsRequired().HasMaxLength(120);
        entity.Property(item => item.City).IsRequired().HasMaxLength(120);
        entity.Property(item => item.State).IsRequired().HasMaxLength(2);
        entity.Property(item => item.ZipCode).IsRequired().HasMaxLength(20);
        entity.Property(item => item.Reference).HasMaxLength(240);
        entity.HasOne(item => item.Customer)
            .WithMany(customer => customer.Addresses)
            .HasForeignKey(item => item.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureOrder(EntityTypeBuilder<Order> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.OrderNumber).IsRequired().HasMaxLength(40);
        entity.Property(item => item.Origin).HasConversion<string>().HasMaxLength(40);
        entity.Property(item => item.Status).HasConversion<string>().HasMaxLength(40);
        entity.Property(item => item.PaymentStatus).HasConversion<string>().HasMaxLength(40);
        entity.Property(item => item.Notes).HasMaxLength(1000);
        Money(entity.Property(item => item.Subtotal));
        Money(entity.Property(item => item.Discount));
        Money(entity.Property(item => item.DeliveryFee));
        Money(entity.Property(item => item.Total));
        entity.HasIndex(item => new { item.CompanyId, item.OrderNumber }).IsUnique();
        entity.HasOne(item => item.Company)
            .WithMany(company => company.Orders)
            .HasForeignKey(item => item.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(item => item.Customer)
            .WithMany(customer => customer.Orders)
            .HasForeignKey(item => item.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureOrderItem(EntityTypeBuilder<OrderItem> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.ProductName).IsRequired().HasMaxLength(160);
        entity.Property(item => item.Notes).HasMaxLength(500);
        Money(entity.Property(item => item.UnitPrice));
        Money(entity.Property(item => item.Total));
        entity.HasOne(item => item.Order)
            .WithMany(order => order.Items)
            .HasForeignKey(item => item.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(item => item.Product)
            .WithMany()
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureOrderItemAdditional(EntityTypeBuilder<OrderItemAdditional> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.Name).IsRequired().HasMaxLength(160);
        Money(entity.Property(item => item.Price));
        Money(entity.Property(item => item.Total));
        entity.HasOne(item => item.OrderItem)
            .WithMany(orderItem => orderItem.Additionals)
            .HasForeignKey(item => item.OrderItemId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(item => item.AdditionalItem)
            .WithMany()
            .HasForeignKey(item => item.AdditionalItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurePayment(EntityTypeBuilder<Payment> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.Method).HasConversion<string>().HasMaxLength(40);
        entity.Property(item => item.Status).HasConversion<string>().HasMaxLength(40);
        Money(entity.Property(item => item.Amount));
        entity.HasOne(item => item.Order)
            .WithMany(order => order.Payments)
            .HasForeignKey(item => item.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureOrderStatusHistory(EntityTypeBuilder<OrderStatusHistory> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.OldStatus).HasConversion<string>().HasMaxLength(40);
        entity.Property(item => item.NewStatus).HasConversion<string>().HasMaxLength(40);
        entity.Property(item => item.Notes).HasMaxLength(500);
        entity.HasOne(item => item.Order)
            .WithMany(order => order.History)
            .HasForeignKey(item => item.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(item => item.ChangedByUser)
            .WithMany()
            .HasForeignKey(item => item.ChangedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureStockItem(EntityTypeBuilder<StockItem> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.Name).IsRequired().HasMaxLength(160);
        entity.Property(item => item.Unit).IsRequired().HasMaxLength(30);
        Quantity(entity.Property(item => item.CurrentQuantity));
        Quantity(entity.Property(item => item.MinimumQuantity));
        entity.HasIndex(item => new { item.CompanyId, item.Name }).IsUnique();
        entity.HasOne(item => item.Company)
            .WithMany()
            .HasForeignKey(item => item.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureStockMovement(EntityTypeBuilder<StockMovement> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.Type).HasConversion<string>().HasMaxLength(40);
        entity.Property(item => item.Reason).IsRequired().HasMaxLength(240);
        Quantity(entity.Property(item => item.Quantity));
        entity.HasOne(item => item.Company)
            .WithMany()
            .HasForeignKey(item => item.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(item => item.StockItem)
            .WithMany(stockItem => stockItem.Movements)
            .HasForeignKey(item => item.StockItemId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(item => item.CreatedByUser)
            .WithMany()
            .HasForeignKey(item => item.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureProductIngredient(EntityTypeBuilder<ProductIngredient> entity)
    {
        entity.HasKey(item => item.Id);
        Quantity(entity.Property(item => item.QuantityRequired));
        entity.HasIndex(item => new { item.ProductId, item.StockItemId }).IsUnique();
        entity.HasOne(item => item.Product)
            .WithMany(product => product.Ingredients)
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(item => item.StockItem)
            .WithMany(stockItem => stockItem.ProductIngredients)
            .HasForeignKey(item => item.StockItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureMarketplaceOrder(EntityTypeBuilder<MarketplaceOrder> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.ExternalOrderId).IsRequired().HasMaxLength(80);
        entity.Property(item => item.Marketplace).IsRequired().HasMaxLength(80);
        entity.Property(item => item.Status).IsRequired().HasMaxLength(80);
        entity.Property(item => item.Payload).IsRequired();
        entity.HasIndex(item => new { item.CompanyId, item.ExternalOrderId }).IsUnique();
        entity.HasOne(item => item.Company)
            .WithMany()
            .HasForeignKey(item => item.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(item => item.Order)
            .WithMany()
            .HasForeignKey(item => item.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureIntegrationEvent(EntityTypeBuilder<IntegrationEvent> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.ExternalEventId).IsRequired().HasMaxLength(80);
        entity.Property(item => item.ExternalOrderId).IsRequired().HasMaxLength(80);
        entity.Property(item => item.Source).IsRequired().HasMaxLength(80);
        entity.Property(item => item.Type).IsRequired().HasMaxLength(80);
        entity.Property(item => item.Status).IsRequired().HasMaxLength(80);
        entity.Property(item => item.Payload).IsRequired();
        entity.HasIndex(item => new { item.CompanyId, item.ExternalEventId }).IsUnique();
        entity.HasOne(item => item.Company)
            .WithMany()
            .HasForeignKey(item => item.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureIntegrationLog(EntityTypeBuilder<IntegrationLog> entity)
    {
        entity.HasKey(item => item.Id);
        entity.Property(item => item.Level).IsRequired().HasMaxLength(40);
        entity.Property(item => item.Message).IsRequired().HasMaxLength(500);
        entity.Property(item => item.Details).HasMaxLength(4000);
        entity.HasOne(item => item.Company)
            .WithMany()
            .HasForeignKey(item => item.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void Money(PropertyBuilder<decimal> property)
    {
        property.HasPrecision(18, 2);
    }

    private static void Quantity(PropertyBuilder<decimal> property)
    {
        property.HasPrecision(18, 3);
    }
}

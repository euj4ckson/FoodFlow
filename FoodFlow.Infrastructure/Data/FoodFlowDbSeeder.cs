using FoodFlow.Domain.Entities;
using FoodFlow.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FoodFlow.Infrastructure.Data;

public static class FoodFlowDbSeeder
{
    public const string DemoAdminEmail = "admin@foodflow.local";
    public const string DemoAdminPassword = "Admin@123";

    public static async Task SeedAsync(FoodFlowDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Companies.AnyAsync(company => company.Document == "00000000000191", cancellationToken))
        {
            return;
        }

        var company = new Company
        {
            Name = "FoodFlow Demo",
            Document = "00000000000191",
            Phone = "+55 11 99999-0000",
            Email = "demo@foodflow.local",
            IsActive = true
        };

        var admin = new User
        {
            CompanyId = company.Id,
            Name = "Admin Demo",
            Email = DemoAdminEmail,
            Role = UserRole.Admin,
            IsActive = true
        };
        admin.PasswordHash = new PasswordHasher<User>().HashPassword(admin, DemoAdminPassword);

        var categories = new[]
        {
            NewCategory(company.Id, "Hambúrgueres", "Hambúrgueres artesanais", 1),
            NewCategory(company.Id, "Bebidas", "Bebidas geladas", 2),
            NewCategory(company.Id, "Combos", "Combos promocionais", 3),
            NewCategory(company.Id, "Padaria", "Itens de padaria", 4),
            NewCategory(company.Id, "Salgados", "Salgados prontos", 5),
            NewCategory(company.Id, "Cafeteria", "Cafes e bebidas quentes", 6)
        };

        var byName = categories.ToDictionary(category => category.Name);
        var products = new[]
        {
            NewProduct(company.Id, byName["Hambúrgueres"].Id, "X-Burger", "Pão, burger, queijo e molho da casa", 24.90m, 18),
            NewProduct(company.Id, byName["Hambúrgueres"].Id, "X-Bacon", "Pão, burger, queijo, bacon e molho da casa", 29.90m, 20),
            NewProduct(company.Id, byName["Combos"].Id, "Combo Burger", "X-Burger com refrigerante lata", 34.90m, 22),
            NewProduct(company.Id, byName["Bebidas"].Id, "Refrigerante lata", "Lata 350ml", 7.50m, 1),
            NewProduct(company.Id, byName["Padaria"].Id, "Pão francês", "Unidade de pão francês", 1.20m, 1),
            NewProduct(company.Id, byName["Salgados"].Id, "Coxinha", "Coxinha de frango com catupiry", 8.90m, 8),
            NewProduct(company.Id, byName["Cafeteria"].Id, "Café expresso", "Café expresso curto", 6.00m, 3)
        };

        var additionals = new[]
        {
            NewAdditional(company.Id, "Bacon extra", 5.00m),
            NewAdditional(company.Id, "Queijo extra", 4.00m),
            NewAdditional(company.Id, "Molho especial", 2.50m),
            NewAdditional(company.Id, "Ovo", 3.50m),
            NewAdditional(company.Id, "Cebola caramelizada", 3.00m)
        };

        var stockItems = new[]
        {
            NewStock(company.Id, "Pão de hambúrguer", "un", 100, 20),
            NewStock(company.Id, "Hamburguer bovino", "un", 80, 15),
            NewStock(company.Id, "Queijo", "fatia", 120, 20),
            NewStock(company.Id, "Bacon", "g", 5000, 800),
            NewStock(company.Id, "Refrigerante lata", "un", 60, 12),
            NewStock(company.Id, "Pão francês", "un", 200, 40),
            NewStock(company.Id, "Massa de coxinha", "un", 80, 20),
            NewStock(company.Id, "Café em grãos", "g", 3000, 500)
        };

        var productByName = products.ToDictionary(product => product.Name);
        var stockByName = stockItems.ToDictionary(stock => stock.Name);
        var ingredients = new[]
        {
            NewIngredient(productByName["X-Burger"].Id, stockByName["Pão de hambúrguer"].Id, 1),
            NewIngredient(productByName["X-Burger"].Id, stockByName["Hamburguer bovino"].Id, 1),
            NewIngredient(productByName["X-Burger"].Id, stockByName["Queijo"].Id, 1),
            NewIngredient(productByName["X-Bacon"].Id, stockByName["Pão de hambúrguer"].Id, 1),
            NewIngredient(productByName["X-Bacon"].Id, stockByName["Hamburguer bovino"].Id, 1),
            NewIngredient(productByName["X-Bacon"].Id, stockByName["Queijo"].Id, 1),
            NewIngredient(productByName["X-Bacon"].Id, stockByName["Bacon"].Id, 80),
            NewIngredient(productByName["Combo Burger"].Id, stockByName["Pão de hambúrguer"].Id, 1),
            NewIngredient(productByName["Combo Burger"].Id, stockByName["Hamburguer bovino"].Id, 1),
            NewIngredient(productByName["Combo Burger"].Id, stockByName["Queijo"].Id, 1),
            NewIngredient(productByName["Combo Burger"].Id, stockByName["Refrigerante lata"].Id, 1),
            NewIngredient(productByName["Refrigerante lata"].Id, stockByName["Refrigerante lata"].Id, 1),
            NewIngredient(productByName["Pão francês"].Id, stockByName["Pão francês"].Id, 1),
            NewIngredient(productByName["Coxinha"].Id, stockByName["Massa de coxinha"].Id, 1),
            NewIngredient(productByName["Café expresso"].Id, stockByName["Café em grãos"].Id, 12)
        };

        db.Companies.Add(company);
        db.Users.Add(admin);
        db.Categories.AddRange(categories);
        db.Products.AddRange(products);
        db.AdditionalItems.AddRange(additionals);
        db.StockItems.AddRange(stockItems);
        db.ProductIngredients.AddRange(ingredients);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static Category NewCategory(Guid companyId, string name, string description, int order)
    {
        return new Category { CompanyId = companyId, Name = name, Description = description, DisplayOrder = order, IsActive = true };
    }

    private static Product NewProduct(Guid companyId, Guid categoryId, string name, string description, decimal price, int preparation)
    {
        return new Product
        {
            CompanyId = companyId,
            CategoryId = categoryId,
            Name = name,
            Description = description,
            Price = price,
            PreparationTimeInMinutes = preparation,
            IsAvailable = true
        };
    }

    private static AdditionalItem NewAdditional(Guid companyId, string name, decimal price)
    {
        return new AdditionalItem { CompanyId = companyId, Name = name, Price = price, IsAvailable = true };
    }

    private static StockItem NewStock(Guid companyId, string name, string unit, decimal current, decimal minimum)
    {
        return new StockItem { CompanyId = companyId, Name = name, Unit = unit, CurrentQuantity = current, MinimumQuantity = minimum, IsActive = true };
    }

    private static ProductIngredient NewIngredient(Guid productId, Guid stockItemId, decimal quantity)
    {
        return new ProductIngredient { ProductId = productId, StockItemId = stockItemId, QuantityRequired = quantity };
    }
}

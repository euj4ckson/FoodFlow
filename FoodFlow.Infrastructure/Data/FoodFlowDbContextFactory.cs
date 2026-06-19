using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FoodFlow.Infrastructure.Data;

public sealed class FoodFlowDbContextFactory : IDesignTimeDbContextFactory<FoodFlowDbContext>
{
    public FoodFlowDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FoodFlowDbContext>();
        optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=FoodFlowManager;Trusted_Connection=True;TrustServerCertificate=True");
        return new FoodFlowDbContext(optionsBuilder.Options);
    }
}

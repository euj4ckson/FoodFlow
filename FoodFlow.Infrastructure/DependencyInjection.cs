using FoodFlow.Application.Abstractions;
using FoodFlow.Infrastructure.Data;
using FoodFlow.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FoodFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=FoodFlowManager;Trusted_Connection=True;TrustServerCertificate=True";

        services.AddDbContext<FoodFlowDbContext>(options =>
            options.UseSqlServer(connectionString, sql => sql.MigrationsAssembly(typeof(FoodFlowDbContext).Assembly.FullName)));

        services.AddScoped<IFoodFlowDbContext>(provider => provider.GetRequiredService<FoodFlowDbContext>());
        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

        return services;
    }
}

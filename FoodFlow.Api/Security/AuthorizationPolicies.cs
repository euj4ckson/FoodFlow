using System.Security.Claims;
using FoodFlow.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace FoodFlow.Api.Security;

public static class AuthorizationPolicies
{
    public const string ManageCompany = nameof(ManageCompany);
    public const string ManageUsers = nameof(ManageUsers);
    public const string ReadCatalog = nameof(ReadCatalog);
    public const string ManageCatalog = nameof(ManageCatalog);
    public const string ManageCustomers = nameof(ManageCustomers);
    public const string ReadOrders = nameof(ReadOrders);
    public const string ManageOrders = nameof(ManageOrders);
    public const string KitchenAccess = nameof(KitchenAccess);
    public const string ReadStock = nameof(ReadStock);
    public const string ManageStock = nameof(ManageStock);
    public const string ViewDashboard = nameof(ViewDashboard);
    public const string ManageIntegrations = nameof(ManageIntegrations);

    public static void AddFoodFlowPolicies(this AuthorizationOptions options)
    {
        var authenticatedCompanyUserPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .RequireClaim("company_id")
            .RequireClaim(ClaimTypes.NameIdentifier)
            .Build();

        options.DefaultPolicy = authenticatedCompanyUserPolicy;
        options.FallbackPolicy = authenticatedCompanyUserPolicy;

        options.AddPolicy(ManageCompany, policy => policy.RequireRole(Role(UserRole.Admin), Role(UserRole.Manager)));
        options.AddPolicy(ManageUsers, policy => policy.RequireRole(Role(UserRole.Admin)));
        options.AddPolicy(ReadCatalog, policy => policy.RequireRole(Role(UserRole.Admin), Role(UserRole.Manager), Role(UserRole.Cashier), Role(UserRole.Kitchen)));
        options.AddPolicy(ManageCatalog, policy => policy.RequireRole(Role(UserRole.Admin), Role(UserRole.Manager)));
        options.AddPolicy(ManageCustomers, policy => policy.RequireRole(Role(UserRole.Admin), Role(UserRole.Manager), Role(UserRole.Cashier)));
        options.AddPolicy(ReadOrders, policy => policy.RequireRole(Role(UserRole.Admin), Role(UserRole.Manager), Role(UserRole.Cashier), Role(UserRole.Delivery)));
        options.AddPolicy(ManageOrders, policy => policy.RequireRole(Role(UserRole.Admin), Role(UserRole.Manager), Role(UserRole.Cashier)));
        options.AddPolicy(KitchenAccess, policy => policy.RequireRole(Role(UserRole.Admin), Role(UserRole.Manager), Role(UserRole.Kitchen)));
        options.AddPolicy(ReadStock, policy => policy.RequireRole(Role(UserRole.Admin), Role(UserRole.Manager), Role(UserRole.Kitchen)));
        options.AddPolicy(ManageStock, policy => policy.RequireRole(Role(UserRole.Admin), Role(UserRole.Manager)));
        options.AddPolicy(ViewDashboard, policy => policy.RequireRole(Role(UserRole.Admin), Role(UserRole.Manager), Role(UserRole.Cashier)));
        options.AddPolicy(ManageIntegrations, policy => policy.RequireRole(Role(UserRole.Admin), Role(UserRole.Manager)));
    }

    private static string Role(UserRole role)
    {
        return role.ToString();
    }
}

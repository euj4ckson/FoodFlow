using FoodFlow.Application.DTOs;
using FoodFlow.Domain.Enums;

namespace FoodFlow.Application.Abstractions;

public interface ICurrentUserContext
{
    Guid? UserId { get; }
    Guid? CompanyId { get; }
    string? Email { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }
}

public static class CurrentUserContextExtensions
{
    public static Guid RequireCompanyId(this ICurrentUserContext currentUser)
    {
        return currentUser.CompanyId ?? throw new UnauthorizedAccessException("Empresa nao encontrada no token.");
    }

    public static Guid RequireUserId(this ICurrentUserContext currentUser)
    {
        return currentUser.UserId ?? throw new UnauthorizedAccessException("Usuario nao encontrado no token.");
    }
}

public interface IOrderNotifier
{
    Task OrderCreatedAsync(Guid companyId, OrderResponse order, CancellationToken cancellationToken = default);
    Task OrderStatusChangedAsync(Guid companyId, OrderResponse order, CancellationToken cancellationToken = default);
    Task PaymentUpdatedAsync(Guid companyId, OrderResponse order, CancellationToken cancellationToken = default);
    Task KitchenOrderUpdatedAsync(Guid companyId, OrderResponse order, CancellationToken cancellationToken = default);
}

public interface IRepository<T> where T : class
{
    IQueryable<T> Query();
    Task<T?> FindAsync(Guid id, CancellationToken cancellationToken = default);
    void Add(T entity);
    void Remove(T entity);
}

public interface IAuthService
{
    Task<AuthResponse> RegisterCompanyAsync(RegisterCompanyRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<MeResponse> MeAsync(Guid userId, CancellationToken cancellationToken = default);
}

public interface ICompanyService
{
    Task<CompanyResponse> GetCurrentAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<CompanyResponse> UpdateCurrentAsync(Guid companyId, UpdateCompanyRequest request, CancellationToken cancellationToken = default);
}

public interface IUserService
{
    Task<IReadOnlyList<UserResponse>> ListAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<UserResponse> CreateAsync(Guid companyId, CreateUserRequest request, CancellationToken cancellationToken = default);
    Task<UserResponse> UpdateAsync(Guid companyId, Guid id, UpdateUserRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid companyId, Guid id, CancellationToken cancellationToken = default);
}

public interface ICatalogService
{
    Task<IReadOnlyList<CategoryResponse>> ListCategoriesAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<CategoryResponse> CreateCategoryAsync(Guid companyId, CategoryRequest request, CancellationToken cancellationToken = default);
    Task<CategoryResponse> UpdateCategoryAsync(Guid companyId, Guid id, CategoryRequest request, CancellationToken cancellationToken = default);
    Task DeleteCategoryAsync(Guid companyId, Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductResponse>> ListProductsAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<ProductResponse> GetProductAsync(Guid companyId, Guid id, CancellationToken cancellationToken = default);
    Task<ProductResponse> CreateProductAsync(Guid companyId, ProductRequest request, CancellationToken cancellationToken = default);
    Task<ProductResponse> UpdateProductAsync(Guid companyId, Guid id, ProductRequest request, CancellationToken cancellationToken = default);
    Task DeleteProductAsync(Guid companyId, Guid id, CancellationToken cancellationToken = default);
    Task<ProductResponse> SetProductAvailabilityAsync(Guid companyId, Guid id, AvailabilityRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AdditionalItemResponse>> ListAdditionalItemsAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<AdditionalItemResponse> CreateAdditionalItemAsync(Guid companyId, AdditionalItemRequest request, CancellationToken cancellationToken = default);
    Task<AdditionalItemResponse> UpdateAdditionalItemAsync(Guid companyId, Guid id, AdditionalItemRequest request, CancellationToken cancellationToken = default);
    Task DeleteAdditionalItemAsync(Guid companyId, Guid id, CancellationToken cancellationToken = default);
}

public interface ICustomerService
{
    Task<IReadOnlyList<CustomerResponse>> ListAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<CustomerResponse> GetAsync(Guid companyId, Guid id, CancellationToken cancellationToken = default);
    Task<CustomerResponse> CreateAsync(Guid companyId, CustomerRequest request, CancellationToken cancellationToken = default);
    Task<CustomerResponse> UpdateAsync(Guid companyId, Guid id, CustomerRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid companyId, Guid id, CancellationToken cancellationToken = default);
}

public interface IOrderService
{
    Task<IReadOnlyList<OrderResponse>> ListAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<OrderResponse> GetAsync(Guid companyId, Guid id, CancellationToken cancellationToken = default);
    Task<OrderResponse> CreateAsync(Guid companyId, Guid? userId, CreateOrderRequest request, CancellationToken cancellationToken = default);
    Task<OrderResponse> UpdateStatusAsync(Guid companyId, Guid id, OrderStatus status, Guid? userId, string? notes, CancellationToken cancellationToken = default);
    Task<OrderResponse> AddPaymentAsync(Guid companyId, Guid id, AddPaymentRequest request, CancellationToken cancellationToken = default);
    Task<OrderResponse> CancelAsync(Guid companyId, Guid id, Guid? userId, string? notes, CancellationToken cancellationToken = default);
}

public interface IKitchenService
{
    Task<IReadOnlyList<OrderResponse>> ListOrdersAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<OrderResponse> StartPreparationAsync(Guid companyId, Guid id, Guid? userId, CancellationToken cancellationToken = default);
    Task<OrderResponse> MarkReadyAsync(Guid companyId, Guid id, Guid? userId, CancellationToken cancellationToken = default);
}

public interface IStockService
{
    Task<IReadOnlyList<StockItemResponse>> ListItemsAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<StockItemResponse> CreateItemAsync(Guid companyId, StockItemRequest request, CancellationToken cancellationToken = default);
    Task<StockItemResponse> UpdateItemAsync(Guid companyId, Guid id, StockItemRequest request, CancellationToken cancellationToken = default);
    Task<StockMovementResponse> CreateMovementAsync(Guid companyId, Guid? userId, StockMovementRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StockItemResponse>> LowStockAsync(Guid companyId, CancellationToken cancellationToken = default);
}

public interface IDashboardService
{
    Task<DashboardSummaryResponse> SummaryAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SalesByPeriodResponse>> SalesByPeriodAsync(Guid companyId, DateTime? start, DateTime? end, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrdersByStatusResponse>> OrdersByStatusAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TopProductResponse>> TopProductsAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PaymentMethodSummaryResponse>> PaymentMethodsAsync(Guid companyId, CancellationToken cancellationToken = default);
}

public interface IIntegrationAppService
{
    Task<FakeMarketplaceEventResponse> GenerateFakeOrderAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<IntegrationSyncResultResponse> SyncMarketplaceAsync(Guid? companyId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<IntegrationLogResponse>> GetLogsAsync(Guid companyId, CancellationToken cancellationToken = default);
}

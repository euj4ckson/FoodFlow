using FoodFlow.Application.DTOs;
using FoodFlow.Domain.Entities;

namespace FoodFlow.Application.Mapping;

public static class MappingExtensions
{
    public static CompanyResponse ToResponse(this Company company)
    {
        return new CompanyResponse(company.Id, company.Name, company.Document, company.Phone, company.Email, company.CreatedAt, company.IsActive);
    }

    public static UserResponse ToResponse(this User user)
    {
        return new UserResponse(user.Id, user.CompanyId, user.Name, user.Email, user.Role, user.IsActive, user.CreatedAt);
    }

    public static CategoryResponse ToResponse(this Category category)
    {
        return new CategoryResponse(category.Id, category.CompanyId, category.Name, category.Description, category.IsActive, category.DisplayOrder);
    }

    public static ProductResponse ToResponse(this Product product)
    {
        return new ProductResponse(
            product.Id,
            product.CompanyId,
            product.CategoryId,
            product.Category?.Name,
            product.Name,
            product.Description,
            product.Price,
            product.PreparationTimeInMinutes,
            product.IsAvailable,
            product.ImageUrl,
            product.CreatedAt,
            product.UpdatedAt);
    }

    public static AdditionalItemResponse ToResponse(this AdditionalItem item)
    {
        return new AdditionalItemResponse(item.Id, item.CompanyId, item.Name, item.Description, item.Price, item.IsAvailable);
    }

    public static CustomerResponse ToResponse(this Customer customer)
    {
        return new CustomerResponse(
            customer.Id,
            customer.CompanyId,
            customer.Name,
            customer.Phone,
            customer.Email,
            customer.CreatedAt,
            customer.Addresses
                .Select(address => new CustomerAddressResponse(
                    address.Id,
                    address.CustomerId,
                    address.Street,
                    address.Number,
                    address.Complement,
                    address.Neighborhood,
                    address.City,
                    address.State,
                    address.ZipCode,
                    address.Reference))
                .ToList());
    }

    public static OrderResponse ToResponse(this Order order)
    {
        return new OrderResponse(
            order.Id,
            order.CompanyId,
            order.CustomerId,
            order.Customer?.Name,
            order.OrderNumber,
            order.Origin,
            order.Status,
            order.PaymentStatus,
            order.Subtotal,
            order.Discount,
            order.DeliveryFee,
            order.Total,
            order.Notes,
            order.CreatedAt,
            order.UpdatedAt,
            order.Items.Select(item => new OrderItemResponse(
                item.Id,
                item.ProductId,
                item.ProductName,
                item.Quantity,
                item.UnitPrice,
                item.Total,
                item.Notes,
                item.Additionals.Select(additional => new OrderItemAdditionalResponse(
                    additional.Id,
                    additional.AdditionalItemId,
                    additional.Name,
                    additional.Price,
                    additional.Quantity,
                    additional.Total)).ToList())).ToList(),
            order.Payments.Select(payment => new PaymentResponse(
                payment.Id,
                payment.Method,
                payment.Status,
                payment.Amount,
                payment.PaidAt)).ToList(),
            order.History
                .OrderBy(history => history.ChangedAt)
                .Select(history => new OrderStatusHistoryResponse(
                    history.Id,
                    history.OldStatus,
                    history.NewStatus,
                    history.ChangedByUserId,
                    history.ChangedAt,
                    history.Notes)).ToList());
    }

    public static StockItemResponse ToResponse(this StockItem item)
    {
        return new StockItemResponse(item.Id, item.CompanyId, item.Name, item.Unit, item.CurrentQuantity, item.MinimumQuantity, item.IsActive);
    }

    public static StockMovementResponse ToResponse(this StockMovement movement)
    {
        return new StockMovementResponse(
            movement.Id,
            movement.CompanyId,
            movement.StockItemId,
            movement.StockItem?.Name ?? string.Empty,
            movement.Type,
            movement.Quantity,
            movement.Reason,
            movement.CreatedAt,
            movement.CreatedByUserId);
    }

    public static IntegrationLogResponse ToResponse(this IntegrationLog log)
    {
        return new IntegrationLogResponse(log.Id, log.CompanyId, log.Level, log.Message, log.Details, log.CreatedAt);
    }
}

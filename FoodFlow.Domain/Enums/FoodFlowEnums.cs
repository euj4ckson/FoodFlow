namespace FoodFlow.Domain.Enums;

public enum UserRole
{
    Admin = 1,
    Manager = 2,
    Cashier = 3,
    Kitchen = 4,
    Delivery = 5
}

public enum OrderOrigin
{
    Counter = 1,
    Delivery = 2,
    Pickup = 3,
    WhatsApp = 4,
    Ifood = 5,
    Marketplace = 6
}

public enum OrderStatus
{
    Received = 1,
    Accepted = 2,
    InPreparation = 3,
    Ready = 4,
    OutForDelivery = 5,
    Delivered = 6,
    Cancelled = 7
}

public enum PaymentMethod
{
    Cash = 1,
    Pix = 2,
    CreditCard = 3,
    DebitCard = 4,
    MealVoucher = 5,
    Online = 6,
    Marketplace = 7
}

public enum PaymentStatus
{
    Pending = 1,
    Paid = 2,
    Refunded = 3,
    Cancelled = 4
}

public enum StockMovementType
{
    In = 1,
    Out = 2,
    Adjustment = 3
}

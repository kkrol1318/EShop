namespace EShop.Checkout.Domain.Aggregates;

public enum OrderStatus
{
    Draft,
    Placed,
    Paid,
    Shipped,
    Delivered,
    Cancelled
}
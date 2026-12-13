namespace EShop.Checkout.Domain.Exceptions;

public sealed class OrderNotFoundException : DomainException
{
    public Guid OrderId { get; }

    public OrderNotFoundException(Guid orderId)
        : base(
            code: "order.not_found",
            message: $"Order with ID '{orderId}' was not found.")
    {
        OrderId = orderId;
    }
}
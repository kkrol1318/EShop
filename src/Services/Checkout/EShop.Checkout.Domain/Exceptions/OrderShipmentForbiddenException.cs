namespace EShop.Checkout.Domain.Exceptions;

public sealed class OrderShipmentForbiddenException : DomainException
{
    public Guid OrderId { get; }

    public OrderShipmentForbiddenException(Guid orderId)
        : base(
            code: "order.shipment_forbidden",
            message: $"Order '{orderId}' must be paid before shipment.")
    {
        OrderId = orderId;
    }
}
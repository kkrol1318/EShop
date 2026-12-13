namespace EShop.Checkout.Domain.Exceptions;

public sealed class OrderModificationForbiddenException : DomainException
{
    public Guid OrderId { get; }

    public OrderModificationForbiddenException(Guid orderId)
        : base(
            code: "order.modification_forbidden",
            message: $"Order '{orderId}' cannot be modified after placement.")
    {
        OrderId = orderId;
    }
}
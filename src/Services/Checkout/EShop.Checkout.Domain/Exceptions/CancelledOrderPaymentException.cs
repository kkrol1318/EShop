namespace EShop.Checkout.Domain.Exceptions;

public sealed class CancelledOrderPaymentException : DomainException
{
    public Guid OrderId { get; }

    public CancelledOrderPaymentException(Guid orderId)
        : base(
            code: "order.cancelled_payment",
            message: $"Cancelled order '{orderId}' cannot be paid.")
    {
        OrderId = orderId;
    }
}
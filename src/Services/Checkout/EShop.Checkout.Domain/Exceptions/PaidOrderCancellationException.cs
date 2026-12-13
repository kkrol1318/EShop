namespace EShop.Checkout.Domain.Exceptions;

public sealed class PaidOrderCancellationException : DomainException
{
    public Guid OrderId { get; }

    public PaidOrderCancellationException(Guid orderId)
        : base(
            code: "order.paid_cancellation",
            message: $"Paid order '{orderId}' cannot be cancelled without a refund.")
    {
        OrderId = orderId;
    }
}
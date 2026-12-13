using EShop.Checkout.Domain.Aggregates;

namespace EShop.Checkout.Domain.Exceptions;

public sealed class OrderTransitionForbiddenException : DomainException
{
    public Guid OrderId { get; }
    public OrderStatus CurrentStatus { get; }
    public string Command { get; }

    public OrderTransitionForbiddenException(
        Guid orderId,
        OrderStatus currentStatus,
        string command)
        : base(
            code: "order.transition_forbidden",
            message: $"Cannot execute '{command}' for order '{orderId}' in status '{currentStatus}' with the given data.")
    {
        OrderId = orderId;
        CurrentStatus = currentStatus;
        Command = command;
    }
}
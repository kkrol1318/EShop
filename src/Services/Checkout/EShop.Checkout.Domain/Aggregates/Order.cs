using EShop.Checkout.Domain.Entities;
using EShop.Checkout.Domain.Exceptions;
using EShop.Checkout.Domain.ValueObjects;

namespace EShop.Checkout.Domain.Aggregates;

public sealed class Order
{
    private readonly List<OrderLine> _items = new();

    public OrderId Id { get; private set; }
    public CustomerId CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public ShippingAddress? ShippingAddress { get; private set; }

    public IReadOnlyCollection<(ProductId ProductId, Quantity Quantity)> Items
        => _items
            .Select(item => (item.ProductId, item.Quantity))
            .ToList()
            .AsReadOnly();

    // Prywatny konstruktor na potrzeby EF Core
    private Order()
    {
    }
    
    private Order(CustomerId customerId)
    {
        Id = new OrderId(Guid.NewGuid());
        CustomerId = customerId;
        Status = OrderStatus.Draft;
    }

    public static Order CreateDraft(CustomerId customerId)
    {
        return new Order(customerId);
    }

    public void AddItem(ProductId productId, Quantity quantity)
    {
        if (Status != OrderStatus.Draft)
            throw new OrderModificationForbiddenException(Id.Value);

        ArgumentNullException.ThrowIfNull(quantity);

        var existingItem = _items.FirstOrDefault(
            item => item.ProductId == productId);

        if (existingItem is not null)
        {
            existingItem.IncreaseQuantity(quantity);
        }
        else
        {
            _items.Add(new OrderLine(productId, quantity));
        }
    }

    public void PlaceOrder(ShippingAddress address)
    {
        if (Status != OrderStatus.Draft ||
            _items.Count == 0 || address is null)
        {
            throw new OrderTransitionForbiddenException(
                Id.Value, Status, nameof(PlaceOrder));
        }

        ShippingAddress = address;
        Status = OrderStatus.Placed;
    }

    public void MarkAsPaid(bool productsReserved, bool paymentConfirmed)
    {
        if (Status == OrderStatus.Cancelled)
            throw new CancelledOrderPaymentException(Id.Value);

        if (Status != OrderStatus.Placed ||
            !productsReserved || !paymentConfirmed)
        {
            throw new OrderTransitionForbiddenException(
                Id.Value, Status, nameof(MarkAsPaid));
        }

        Status = OrderStatus.Paid;
    }

    public void CancelOrder()
    {
        if (Status == OrderStatus.Paid ||
            Status == OrderStatus.Shipped)
        {
            throw new PaidOrderCancellationException(Id.Value);
        }

        if (Status != OrderStatus.Draft &&
            Status != OrderStatus.Placed)
        {
            throw new OrderTransitionForbiddenException(
                Id.Value, Status, nameof(CancelOrder));
        }

        Status = OrderStatus.Cancelled;
    }

    public void MarkAsShipped(bool handedToCourier)
    {
        if (Status != OrderStatus.Paid)
            throw new OrderShipmentForbiddenException(Id.Value);

        if (!handedToCourier)
        {
            throw new OrderTransitionForbiddenException(
                Id.Value, Status, nameof(MarkAsShipped));
        }

        Status = OrderStatus.Shipped;
    }

    public void MarkAsDelivered(bool deliveryConfirmed)
    {
        if (Status != OrderStatus.Shipped || !deliveryConfirmed)
        {
            throw new OrderTransitionForbiddenException(
                Id.Value, Status, nameof(MarkAsDelivered));
        }

        Status = OrderStatus.Delivered;
    }
}
using EShop.Checkout.Domain.Aggregates;
using EShop.Checkout.Domain.Exceptions;
using EShop.Checkout.Domain.ValueObjects;
using Xunit;

namespace EShop.Checkout.Domain.Tests;

public class OrderTests
{
    [Fact]
    public void CreateDraft_WhenValidCustomerId_CreatesDraftOrder()
    {
        // Arrange
        var customerId = new CustomerId(Guid.NewGuid());

        // Act
        var order = Order.CreateDraft(customerId);

        // Assert
        Assert.NotEqual(Guid.Empty, order.Id.Value);
        Assert.Equal(customerId, order.CustomerId);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void MarkAsPaid_WhenOrderIsPlaced_ChangesStatusToPaid()
    {
        // Arrange
        var order = CreatePlacedOrder();

        // Act
        order.MarkAsPaid(productsReserved: true, paymentConfirmed: true);

        // Assert
        Assert.Equal(OrderStatus.Paid, order.Status);
    }

    [Fact]
    public void MarkAsShipped_WhenOrderIsPaid_ChangesStatusToShipped()
    {
        // Arrange
        var order = CreatePlacedOrder();
        order.MarkAsPaid(productsReserved: true, paymentConfirmed: true);

        // Act
        order.MarkAsShipped(handedToCourier: true);

        // Assert
        Assert.Equal(OrderStatus.Shipped, order.Status);
    }

    [Fact]
    public void CancelOrder_WhenOrderIsPaid_ThrowsException()
    {
        // Arrange
        var order = CreatePlacedOrder();
        order.MarkAsPaid(productsReserved: true, paymentConfirmed: true);

        // Act & Assert
        var ex = Assert.Throws<PaidOrderCancellationException>(
            () => order.CancelOrder());

        Assert.Equal(order.Id.Value, ex.OrderId);
        Assert.Equal("order.paid_cancellation", ex.Code);
        Assert.Equal(OrderStatus.Paid, order.Status);
    }

    [Fact]
    public void MarkAsPaid_WhenOrderIsCancelled_ThrowsException()
    {
        // Arrange
        var order = CreatePlacedOrder();
        order.CancelOrder();

        // Act & Assert
        var ex = Assert.Throws<CancelledOrderPaymentException>(
            () => order.MarkAsPaid(productsReserved: true, paymentConfirmed: true));

        Assert.Equal(order.Id.Value, ex.OrderId);
        Assert.Equal("order.cancelled_payment", ex.Code);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void MarkAsShipped_WhenOrderIsNotPaid_ThrowsException()
    {
        // Arrange
        var order = CreatePlacedOrder();

        // Act & Assert
        var ex = Assert.Throws<OrderShipmentForbiddenException>(
            () => order.MarkAsShipped(handedToCourier: true));

        Assert.Equal(order.Id.Value, ex.OrderId);
        Assert.Equal("order.shipment_forbidden", ex.Code);
        Assert.Equal(OrderStatus.Placed, order.Status);
    }

    [Fact]
    public void AddItem_WhenOrderIsPlaced_ThrowsException()
    {
        // Arrange
        var order = CreatePlacedOrder();

        // Act & Assert
        var ex = Assert.Throws<OrderModificationForbiddenException>(
            () => order.AddItem(
                new ProductId(Guid.NewGuid()),
                new Quantity(1)));

        Assert.Equal(order.Id.Value, ex.OrderId);
        Assert.Equal(OrderStatus.Placed, order.Status);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    public void MarkAsPaid_WhenConditionsNotMet_ThrowsException(
        bool productsReserved,
        bool paymentConfirmed)
    {
        // Arrange
        var order = CreatePlacedOrder();

        // Act & Assert
        var ex = Assert.Throws<OrderTransitionForbiddenException>(
            () => order.MarkAsPaid(productsReserved, paymentConfirmed));

        Assert.Equal(order.Id.Value, ex.OrderId);
        Assert.Equal(OrderStatus.Placed, ex.CurrentStatus);
        Assert.Equal(OrderStatus.Placed, order.Status);
    }

    private static Order CreatePlacedOrder()
    {
        var order = Order.CreateDraft(new CustomerId(Guid.NewGuid()));

        order.AddItem(new ProductId(Guid.NewGuid()), new Quantity(1));

        var address = new ShippingAddress(
            "Krakowska 10",
            "30-001",
            "Krakow",
            "Poland");

        order.PlaceOrder(address);

        return order;
    }
}
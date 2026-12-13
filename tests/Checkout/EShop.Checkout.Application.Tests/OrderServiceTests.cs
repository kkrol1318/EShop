using EShop.Checkout.Application.Repositories;
using EShop.Checkout.Application.Services;
using EShop.Checkout.Domain.Aggregates;
using EShop.Checkout.Domain.Exceptions;
using EShop.Checkout.Domain.ValueObjects;
using Moq;
using Xunit;

namespace EShop.Checkout.Application.Tests;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _repositoryMock = new();
    private readonly OrderService _sut;

    public OrderServiceTests()
    {
        _sut = new OrderService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CreateOrderAsync_WhenValidCustomerId_CreatesAndSavesOrder()
    {
        // Arrange
        var customerId = Guid.NewGuid();

        _repositoryMock
            .Setup(r => r.SaveAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.CreateOrderAsync(customerId);

        // Assert
        Assert.NotEqual(Guid.Empty, result.OrderId);
        Assert.Equal(customerId, result.CustomerId);
        Assert.Equal("Draft", result.Status);
        Assert.Empty(result.Items);

        _repositoryMock.Verify(
            r => r.SaveAsync(
                It.Is<Order>(o => o.CustomerId.Value == customerId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task AddItemAsync_WhenOrderExists_UpdatesOrderAndSaves()
    {
        // Arrange
        var order = Order.CreateDraft(
            new CustomerId(Guid.NewGuid()));

        var productId = Guid.NewGuid();

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                order.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        _repositoryMock
            .Setup(r => r.SaveAsync(
                order,
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.AddItemAsync(
            order.Id.Value, productId, 2);

        // Assert
        var item = Assert.Single(result.Items);

        Assert.Equal(productId, item.ProductId);
        Assert.Equal(2, item.Quantity);

        _repositoryMock.Verify(
            r => r.SaveAsync(
                order,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task PlaceOrderAsync_WhenOrderDoesNotExist_ThrowsExceptionAndNeverSaves()
    {
        // Arrange
        var missingOrderId = Guid.NewGuid();

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                new OrderId(missingOrderId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<OrderNotFoundException>(
            () => _sut.PlaceOrderAsync(
                missingOrderId,
                "Krakowska 10",
                "30-001",
                "Krakow",
                "Poland"));

        Assert.Equal(missingOrderId, ex.OrderId);

        _repositoryMock.Verify(
            r => r.SaveAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_WhenOrderIsPlaced_ThrowsExceptionAndNeverSaves()
    {
        // Arrange
        var order = Order.CreateDraft(
            new CustomerId(Guid.NewGuid()));

        order.AddItem(
            new ProductId(Guid.NewGuid()),
            new Quantity(1));

        order.PlaceOrder(new ShippingAddress(
            "Krakowska 10",
            "30-001",
            "Krakow",
            "Poland"));

        _repositoryMock
            .Setup(r => r.GetByIdAsync(
                order.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        // Act & Assert
        await Assert.ThrowsAsync<OrderModificationForbiddenException>(
            () => _sut.AddItemAsync(
                order.Id.Value,
                Guid.NewGuid(),
                2));

        _repositoryMock.Verify(
            r => r.SaveAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
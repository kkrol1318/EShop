using EShop.Checkout.Domain.Exceptions;
using EShop.Checkout.Domain.ValueObjects;
using Xunit;

namespace EShop.Checkout.Domain.Tests;

public class QuantityTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(50)]
    [InlineData(99)]
    public void Constructor_WhenValidQuantity_CreatesQuantity(int value)
    {
        // Act
        var quantity = new Quantity(value);

        // Assert
        Assert.Equal(value, quantity.Value);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(100)]
    public void Constructor_WhenInvalidQuantity_ThrowsException(int value)
    {
        // Act & Assert
        var ex = Assert.Throws<InvalidQuantityException>(
            () => new Quantity(value));

        Assert.Equal(value, ex.AttemptedQuantity);
    }

    [Fact]
    public void Add_WhenValidQuantity_ReturnsNewQuantity()
    {
        // Arrange
        var quantity = new Quantity(5);

        // Act
        var result = quantity.Add(new Quantity(3));

        // Assert
        Assert.Equal(8, result.Value);
        Assert.Equal(5, quantity.Value);
    }

    [Fact]
    public void Add_WhenLimitExceeded_ThrowsException()
    {
        // Arrange
        var quantity = new Quantity(90);

        // Act & Assert
        var ex = Assert.Throws<InvalidQuantityException>(
            () => quantity.Add(new Quantity(10)));

        Assert.Equal(100, ex.AttemptedQuantity);
        Assert.Equal(90, quantity.Value);
    }
}
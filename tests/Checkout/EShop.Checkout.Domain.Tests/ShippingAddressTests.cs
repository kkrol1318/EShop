using EShop.Checkout.Domain.ValueObjects;
using Xunit;

namespace EShop.Checkout.Domain.Tests;

public class ShippingAddressTests
{
    [Fact]
    public void Constructor_WhenValidDataProvided_CreatesAddress()
    {
        // Arrange & Act
        var address = new ShippingAddress(
            "Krakowska 10",
            "30-001",
            "Krakow",
            "Poland");

        // Assert
        Assert.Equal("Krakowska 10", address.Street);
        Assert.Equal("30-001", address.PostalCode);
        Assert.Equal("Krakow", address.City);
        Assert.Equal("Poland", address.Country);
    }

    [Theory]
    [InlineData("", "30-001", "Krakow", "Poland")]
    [InlineData("Krakowska 10", "", "Krakow", "Poland")]
    [InlineData("Krakowska 10", "30-001", "", "Poland")]
    [InlineData("Krakowska 10", "30-001", "Krakow", "")]
    [InlineData("   ", "30-001", "Krakow", "Poland")]
    [InlineData(null, "30-001", "Krakow", "Poland")]
    public void Constructor_WhenInvalidDataProvided_ThrowsException(
        string? street,
        string? postalCode,
        string? city,
        string? country)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new ShippingAddress(
                street!,
                postalCode!,
                city!,
                country!));
    }

    [Fact]
    public void ChangeStreet_WhenValidStreetProvided_ReturnsNewAddress()
    {
        // Arrange
        var address = new ShippingAddress(
            "Krakowska 10",
            "30-001",
            "Krakow",
            "Poland");

        // Act
        var newAddress = address.ChangeStreet("Dluga 15");

        // Assert
        Assert.NotSame(address, newAddress);
        Assert.Equal("Krakowska 10", address.Street);
        Assert.Equal("Dluga 15", newAddress.Street);
        Assert.Equal(address.PostalCode, newAddress.PostalCode);
        Assert.Equal(address.City, newAddress.City);
        Assert.Equal(address.Country, newAddress.Country);
    }
}
using Xunit;
using EShop.Application;

namespace EShop.Application.Tests;

public class CardServiceTests
{
    [Fact]
    public void ValidateCard_ValidNumber_ReturnsTrue()
    {
        // Arrange
        var service = new CardService();
        string cardNumber = "4532289052809181";

        // Act
        bool result = service.ValidateCard(cardNumber);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void ValidateCard_InvalidChecksum_ReturnsFalse()
    {
        // Arrange
        var service = new CardService();
        string cardNumber = "4532289052809182";

        // Act
        bool result = service.ValidateCard(cardNumber);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData("4532 2080 2150 4434")]
    [InlineData("4024-0071-6540-1778")]
    [InlineData("3497 7965 8312 797")]
    [InlineData("345-470-784-783-010")]
    [InlineData("5530016454538418")]
    public void ValidateCard_ValidNumberWithAcceptedFormat_ReturnsTrue(
        string cardNumber)
    {
        // Arrange
        var service = new CardService();

        // Act
        bool result = service.ValidateCard(cardNumber);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("---")]
    [InlineData("453228905280ABCD")]
    public void ValidateCard_InvalidCharactersOrEmptyInput_ReturnsFalse(
        string cardNumber)
    {
        // Arrange
        var service = new CardService();

        // Act
        bool result = service.ValidateCard(cardNumber);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData("400000000002", false)]
    [InlineData("4000000000006", true)]
    [InlineData("4000000000000000006", true)]
    [InlineData("40000000000000000002", false)]
    public void ValidateCard_NumberLength_ReturnsExpectedResult(
        string cardNumber, bool expected)
    {
        // Arrange
        var service = new CardService();

        // Act
        bool result = service.ValidateCard(cardNumber);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("3497 7965 8312 797", "American Express")]
    [InlineData("345-470-784-783-010", "American Express")]
    [InlineData("378523393817437", "American Express")]
    [InlineData("4024-0071-6540-1778", "Visa")]
    [InlineData("4532 2080 2150 4434", "Visa")]
    [InlineData("4532289052809181", "Visa")]
    [InlineData("5530016454538418", "MasterCard")]
    [InlineData("5551561443896215", "MasterCard")]
    [InlineData("5131208517986691", "MasterCard")]
    public void GetCardType_KnownCardNumber_ReturnsExpectedCardType(
        string cardNumber, string expected)
    {
        // Arrange
        var service = new CardService();

        // Act
        string result = service.GetCardType(cardNumber);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("1234567890123456")]
    [InlineData("ABCD")]
    [InlineData("411111111111")]
    public void GetCardType_UnrecognizedCardNumber_ReturnsUnknown(
        string cardNumber)
    {
        // Arrange
        var service = new CardService();

        // Act
        string result = service.GetCardType(cardNumber);

        // Assert
        Assert.Equal("Unknown", result);
    }
}
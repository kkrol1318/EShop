namespace EShop.Checkout.Presentation.Contracts;

public sealed record PlaceOrderRequest(
    string Street,
    string PostalCode,
    string City,
    string Country);
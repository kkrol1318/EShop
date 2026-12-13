namespace EShop.Checkout.Application.DTOs;

public sealed record OrderItemDto(
    Guid ProductId,
    int Quantity);

public sealed record ShippingAddressDto(
    string Street,
    string PostalCode,
    string City,
    string Country);

public sealed record OrderDto(
    Guid OrderId,
    Guid CustomerId,
    string Status,
    IReadOnlyList<OrderItemDto> Items,
    ShippingAddressDto? ShippingAddress);
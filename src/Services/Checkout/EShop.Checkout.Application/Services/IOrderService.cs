using EShop.Checkout.Application.DTOs;

namespace EShop.Checkout.Application.Services;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(
        Guid customerId,
        CancellationToken cancellationToken = default);

    Task<OrderDto?> GetOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderDto>> GetOrdersByCustomerIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default);

    Task<OrderDto> AddItemAsync(
        Guid orderId,
        Guid productId,
        int quantity,
        CancellationToken cancellationToken = default);

    Task<OrderDto> PlaceOrderAsync(
        Guid orderId,
        string street,
        string postalCode,
        string city,
        string country,
        CancellationToken cancellationToken = default);

    Task DeleteOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);
}
using EShop.Checkout.Application.DTOs;
using EShop.Checkout.Application.Repositories;
using EShop.Checkout.Domain.Aggregates;
using EShop.Checkout.Domain.Exceptions;
using EShop.Checkout.Domain.ValueObjects;

namespace EShop.Checkout.Application.Services;

public sealed class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderDto> CreateOrderAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        var order = Order.CreateDraft(new CustomerId(customerId));

        await _orderRepository.SaveAsync(order, cancellationToken);

        return MapToDto(order);
    }

    public async Task<OrderDto?> GetOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(
            new OrderId(orderId), cancellationToken);

        return order is null ? null : MapToDto(order);
    }

    public async Task<OrderDto> AddItemAsync(
        Guid orderId,
        Guid productId,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        var order = await GetExistingOrderOrThrowAsync(
            orderId, cancellationToken);

        order.AddItem(
            new ProductId(productId),
            new Quantity(quantity));

        await _orderRepository.SaveAsync(order, cancellationToken);

        return MapToDto(order);
    }

    public async Task<OrderDto> PlaceOrderAsync(
        Guid orderId,
        string street,
        string postalCode,
        string city,
        string country,
        CancellationToken cancellationToken = default)
    {
        var order = await GetExistingOrderOrThrowAsync(
            orderId, cancellationToken);

        var address = new ShippingAddress(
            street, postalCode, city, country);

        order.PlaceOrder(address);

        await _orderRepository.SaveAsync(order, cancellationToken);

        return MapToDto(order);
    }

    private async Task<Order> GetExistingOrderOrThrowAsync(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(
            new OrderId(orderId), cancellationToken);

        return order ?? throw new OrderNotFoundException(orderId);
    }

    public async Task<IReadOnlyList<OrderDto>> GetOrdersByCustomerIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        var orders = await _orderRepository.GetByCustomerIdAsync(
            new CustomerId(customerId),
            cancellationToken);

        return orders.Select(MapToDto).ToList();
    }

    public async Task DeleteOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(
            new OrderId(orderId),
            cancellationToken);

        if (order is null)
            throw new OrderNotFoundException(orderId);

        await _orderRepository.DeleteAsync(
            order,
            cancellationToken);
    }

    private static OrderDto MapToDto(Order order)
    {
        var address = order.ShippingAddress;

        return new OrderDto(
            order.Id.Value,
            order.CustomerId.Value,
            order.Status.ToString(),
            order.Items
                .Select(i => new OrderItemDto(
                    i.ProductId.Value,
                    i.Quantity.Value))
                .ToList(),
            address is null
                ? null
                : new ShippingAddressDto(
                    address.Street,
                    address.PostalCode,
                    address.City,
                    address.Country));
    }
}
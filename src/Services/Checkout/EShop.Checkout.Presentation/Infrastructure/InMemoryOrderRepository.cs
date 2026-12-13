using System.Collections.Concurrent;
using EShop.Checkout.Application.Repositories;
using EShop.Checkout.Domain.Aggregates;
using EShop.Checkout.Domain.ValueObjects;

namespace EShop.Checkout.Presentation.Infrastructure;

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<OrderId, Order> _storage = new();

    public Task<Order?> GetByIdAsync(
        OrderId orderId,
        CancellationToken cancellationToken = default)
    {
        _storage.TryGetValue(orderId, out var order);

        return Task.FromResult(order);
    }

    public Task SaveAsync(
        Order order,
        CancellationToken cancellationToken = default)
    {
        _storage[order.Id] = order;

        return Task.CompletedTask;
    }
}
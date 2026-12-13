using EShop.Checkout.Domain.Aggregates;
using EShop.Checkout.Domain.ValueObjects;

namespace EShop.Checkout.Application.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(
        OrderId orderId,
        CancellationToken cancellationToken = default);

    Task SaveAsync(
        Order order,
        CancellationToken cancellationToken = default);
}
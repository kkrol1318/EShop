using EShop.Checkout.Domain.Aggregates;
using EShop.Checkout.Domain.ValueObjects;

namespace EShop.Checkout.Application.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(
        OrderId orderId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Order>> GetByCustomerIdAsync(
        CustomerId customerId,
        CancellationToken cancellationToken = default);

    Task SaveAsync(
        Order order,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Order order,
        CancellationToken cancellationToken = default);
}
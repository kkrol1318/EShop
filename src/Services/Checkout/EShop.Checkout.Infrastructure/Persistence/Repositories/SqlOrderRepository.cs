using EShop.Checkout.Application.Repositories;
using EShop.Checkout.Domain.Aggregates;
using EShop.Checkout.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace EShop.Checkout.Infrastructure.Persistence.Repositories;

internal sealed class SqlOrderRepository : IOrderRepository
{
    private readonly CheckoutDbContext _dbContext;

    public SqlOrderRepository(CheckoutDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Order?> GetByIdAsync(
        OrderId orderId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Orders
            .Include("_items")
            .FirstOrDefaultAsync(
                o => o.Id == orderId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetByCustomerIdAsync(
        CustomerId customerId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Orders
            .AsNoTracking()
            .Include("_items")
            .Where(o => o.CustomerId == customerId)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveAsync(
        Order order,
        CancellationToken cancellationToken = default)
    {
        if (_dbContext.Entry(order).State == EntityState.Detached)
        {
            await _dbContext.Orders.AddAsync(
                order, cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        Order order,
        CancellationToken cancellationToken = default)
    {
        _dbContext.Orders.Remove(order);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
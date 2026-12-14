using EShop.Checkout.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace EShop.Checkout.Infrastructure.Persistence;

internal sealed class CheckoutDbContext : DbContext
{
    public CheckoutDbContext(
        DbContextOptions<CheckoutDbContext> options)
        : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(CheckoutDbContext).Assembly);
    }
}
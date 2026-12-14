using EShop.Checkout.Domain.Aggregates;
using EShop.Checkout.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EShop.Checkout.Infrastructure.Persistence.Seeders;

internal sealed class CheckoutDataSeeder : ICheckoutDataSeeder
{
    public static readonly Guid DemoCustomerId =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    private static readonly Guid FirstProductId =
        Guid.Parse("22222222-2222-2222-2222-222222222222");

    private static readonly Guid SecondProductId =
        Guid.Parse("33333333-3333-3333-3333-333333333333");

    private readonly CheckoutDbContext _dbContext;
    private readonly ILogger<CheckoutDataSeeder> _logger;

    public CheckoutDataSeeder(
        CheckoutDbContext dbContext,
        ILogger<CheckoutDataSeeder> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task SeedAsync(
        CancellationToken cancellationToken = default)
    {
        // 1. Przygotowanie schematu bazy danych
        if (_dbContext.Database.IsRelational())
        {
            await _dbContext.Database.MigrateAsync(
                cancellationToken);
        }
        else
        {
            await _dbContext.Database.EnsureCreatedAsync(
                cancellationToken);
        }

        // 2. Gwarancja idempotentności
        if (await _dbContext.Orders.AnyAsync(cancellationToken))
        {
            _logger.LogInformation(
                "Database already contains orders. Skipping CheckoutDataSeeder.");

            return;
        }

        // 3. Budowa obiektów przez metody domenowe

        // Zamówienie nr 1 - gotowe do złożenia
        var draftOrder = Order.CreateDraft(
            new CustomerId(DemoCustomerId));

        draftOrder.AddItem(
            new ProductId(FirstProductId),
            new Quantity(2));

        draftOrder.AddItem(
            new ProductId(SecondProductId),
            new Quantity(1));

        // Zamówienie nr 2 - przypadek brzegowy
        var placedOrder = Order.CreateDraft(
            new CustomerId(DemoCustomerId));

        placedOrder.AddItem(
            new ProductId(SecondProductId),
            new Quantity(1));

        placedOrder.PlaceOrder(
            new ShippingAddress(
                "Krakowska 10",
                "30-001",
                "Krakow",
                "Poland"));

        // 4. Zapis obu agregatów
        await _dbContext.Orders.AddRangeAsync(
            [draftOrder, placedOrder],
            cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Seeded 2 initial orders. DraftOrderId: {DraftOrderId}, PlacedOrderId: {PlacedOrderId}",
            draftOrder.Id.Value,
            placedOrder.Id.Value);
    }
}
namespace EShop.Checkout.Infrastructure.Persistence.Seeders;

public interface ICheckoutDataSeeder
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}
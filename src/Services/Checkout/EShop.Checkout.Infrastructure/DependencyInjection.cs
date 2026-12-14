using EShop.Checkout.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using EShop.Checkout.Application.Repositories;
using EShop.Checkout.Infrastructure.Persistence.Repositories;
using EShop.Checkout.Infrastructure.Persistence.Seeders;

namespace EShop.Checkout.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        bool useInMemory = bool.TryParse(
            configuration["Persistence:UseInMemoryDatabase"],
            out bool parsed) && parsed;

        services.AddDbContext<CheckoutDbContext>(options =>
        {
            if (useInMemory)
            {
                var dbName = configuration["Persistence:InMemoryDatabaseName"]
                    ?? "EShopCheckoutInMemoryDb";

                options.UseInMemoryDatabase(dbName);
            }
            else
            {
                var connectionString = configuration.GetConnectionString("CheckoutDb")
                    ?? throw new InvalidOperationException(
                        "Missing connection string 'CheckoutDb' in configuration.");

                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.MigrationsHistoryTable(
                        "__EFMigrationsHistory", "checkout");
                });
            }
        });
        

        services.AddScoped<IOrderRepository, SqlOrderRepository>();

        services.AddScoped<ICheckoutDataSeeder, CheckoutDataSeeder>();

        return services;
    }
}
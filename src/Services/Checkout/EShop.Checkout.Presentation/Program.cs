using EShop.Checkout.Application.Services;
using EShop.Checkout.Infrastructure;
using EShop.Checkout.Infrastructure.Persistence.Seeders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddOpenApi();

var app = builder.Build();

// Inicjalizacja danych testowych wyłącznie w środowisku deweloperskim
if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();

    var seeder = scope.ServiceProvider
        .GetRequiredService<ICheckoutDataSeeder>();

    await seeder.SeedAsync();

    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
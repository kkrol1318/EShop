using EShop.Checkout.Domain.ValueObjects;

namespace EShop.Checkout.Domain.Entities;

public sealed class OrderLine
{
    public ProductId ProductId { get; private set; }
    public Quantity Quantity { get; private set; }

    // Prywatny konstruktor na potrzeby EF Core
    private OrderLine()
    {
        Quantity = null!;
    }

    internal OrderLine(ProductId productId, Quantity quantity)
    {
        ProductId = productId;
        Quantity = quantity;
    }

    internal void IncreaseQuantity(Quantity quantity)
    {
        Quantity = Quantity.Add(quantity);
    }
}
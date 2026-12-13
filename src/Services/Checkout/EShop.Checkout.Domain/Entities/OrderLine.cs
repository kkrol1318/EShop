using EShop.Checkout.Domain.ValueObjects;

namespace EShop.Checkout.Domain.Entities;

internal sealed class OrderLine
{
    public ProductId ProductId { get; }
    public Quantity Quantity { get; private set; }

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
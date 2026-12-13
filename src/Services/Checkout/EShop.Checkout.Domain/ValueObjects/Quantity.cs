using EShop.Checkout.Domain.Exceptions;

namespace EShop.Checkout.Domain.ValueObjects;

public sealed record Quantity
{
    public int Value { get; }

    public Quantity(int value)
    {
        if (value < 1 || value > 99)
            throw new InvalidQuantityException(value);

        Value = value;
    }

    public Quantity Add(Quantity other)
    {
        return new Quantity(Value + other.Value);
    }
}
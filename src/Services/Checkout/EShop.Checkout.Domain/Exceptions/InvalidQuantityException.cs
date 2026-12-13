namespace EShop.Checkout.Domain.Exceptions;

public sealed class InvalidQuantityException : DomainException
{
    public int AttemptedQuantity { get; }

    public InvalidQuantityException(int attemptedQuantity)
        : base(
            code: "cart.invalid_quantity",
            message: $"Item quantity must be between 1 and 99, but was {attemptedQuantity}.")
    {
        AttemptedQuantity = attemptedQuantity;
    }
}
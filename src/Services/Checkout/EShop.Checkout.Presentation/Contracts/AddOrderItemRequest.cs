namespace EShop.Checkout.Presentation.Contracts;

public sealed record AddOrderItemRequest(
    Guid ProductId,
    int Quantity);
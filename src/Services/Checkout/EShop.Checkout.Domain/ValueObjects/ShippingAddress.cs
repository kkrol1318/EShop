namespace EShop.Checkout.Domain.ValueObjects;

public sealed record ShippingAddress
{
    public string Street { get; }
    public string PostalCode { get; }
    public string City { get; }
    public string Country { get; }

    public ShippingAddress(
        string street,
        string postalCode,
        string city,
        string country)
    {
        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Street cannot be empty.", nameof(street));

        if (string.IsNullOrWhiteSpace(postalCode))
            throw new ArgumentException("Postal code cannot be empty.", nameof(postalCode));

        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be empty.", nameof(city));

        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException("Country cannot be empty.", nameof(country));

        Street = street;
        PostalCode = postalCode;
        City = city;
        Country = country;
    }

    public ShippingAddress ChangeStreet(string newStreet)
    {
        return new ShippingAddress(newStreet, PostalCode, City, Country);
    }
}
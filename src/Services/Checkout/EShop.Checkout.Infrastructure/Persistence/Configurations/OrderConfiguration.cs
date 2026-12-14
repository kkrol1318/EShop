using EShop.Checkout.Domain.Aggregates;
using EShop.Checkout.Domain.Entities;
using EShop.Checkout.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EShop.Checkout.Infrastructure.Persistence.Configurations;

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders", schema: "checkout");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id)
            .HasConversion(id => id.Value, value => new OrderId(value))
            .ValueGeneratedNever();

        builder.Property(o => o.CustomerId)
            .HasConversion(id => id.Value, value => new CustomerId(value))
            .IsRequired();

        builder.Property(o => o.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.OwnsOne(o => o.ShippingAddress, addressBuilder =>
        {
            addressBuilder.Property(a => a.Street)
                .HasColumnName("ShippingStreet")
                .HasMaxLength(150)
                .IsRequired();

            addressBuilder.Property(a => a.PostalCode)
                .HasColumnName("ShippingPostalCode")
                .HasMaxLength(16)
                .IsRequired();

            addressBuilder.Property(a => a.City)
                .HasColumnName("ShippingCity")
                .HasMaxLength(100)
                .IsRequired();

            addressBuilder.Property(a => a.Country)
                .HasColumnName("ShippingCountry")
                .HasMaxLength(100)
                .IsRequired();
        });

        builder.Navigation(o => o.ShippingAddress)
            .IsRequired(false);

        builder.Ignore(o => o.Items);

        builder.OwnsMany<OrderLine>("_items", lineBuilder =>
        {
            lineBuilder.ToTable("OrderLines", schema: "checkout");

            lineBuilder.WithOwner().HasForeignKey("OrderId");

            lineBuilder.HasKey("OrderId", nameof(OrderLine.ProductId));

            lineBuilder.Property(l => l.ProductId)
                .HasConversion(id => id.Value, value => new ProductId(value))
                .ValueGeneratedNever();

            lineBuilder.Property(l => l.Quantity)
                .HasConversion(q => q.Value, value => new Quantity(value))
                .IsRequired();
        });

        builder.Navigation("_items")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
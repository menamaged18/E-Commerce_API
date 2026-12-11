using E_Commerce.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Infrastructure.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(o => o.SubTotal)
            .HasColumnType("decimal(8,2)");

        builder.Property(o => o.Total)
            .HasColumnType("decimal(8,2)");

        builder.OwnsOne(o => o.ShippingAddress, shippingAddress =>
        {
            shippingAddress.Property(a => a.FirstName).HasMaxLength(50);
            shippingAddress.Property(a => a.LastName).HasMaxLength(50);
            shippingAddress.Property(a => a.Street).HasMaxLength(50);
            shippingAddress.Property(a => a.City).HasMaxLength(50);
            shippingAddress.Property(a => a.Country).HasMaxLength(50);
        });
    }
}

using MatShop.Domain.OrderAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MatShop.Infrastructure.Persistent.EF.Configurations;

public class ShippingMethodConfiguration : IEntityTypeConfiguration<ShippingMethod>
{
    public void Configure(EntityTypeBuilder<ShippingMethod> builder)
    {
        builder.ToTable("ShippingMethods");

        builder.HasKey(method => method.Id);

        builder.Property(method => method.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.OwnsOne(method => method.Price, price =>
        {
            price.Property(value => value.RialValue)
                .HasColumnName("Price")
                .IsRequired();
        });
    }
}

using MatShop.Domain.OrderAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MatShop.Infrastructure.Persistent.EF.Configurations;

public class OrderDiscountConfiguration : IEntityTypeConfiguration<OrderDiscount>
{
    public void Configure(EntityTypeBuilder<OrderDiscount> builder)
    {
        builder.ToTable("OrderDiscounts");

        builder.HasKey(discount => discount.Id);

        builder.Property(discount => discount.DiscountCode)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(discount => discount.DiscountCode)
            .IsUnique();
    }
}

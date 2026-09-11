using MatShop.Domain.OrderAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MatShop.Infrastructure.Persistent.EF.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(order => order.Id);

        builder.Property(order => order.Authority)
            .HasMaxLength(100);

        builder.OwnsOne(order => order.TotalPrice, totalPrice =>
        {
            totalPrice.Property(value => value.RialValue)
                .HasColumnName("TotalPrice");
        });

        builder.HasOne(order => order.User)
            .WithMany(user => user.Orders)
            .HasForeignKey(order => order.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(order => order.ShippingMethod)
            .WithMany()
            .HasForeignKey(order => order.ShippingMethodId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(order => order.OrderAddress)
            .WithMany()
            .HasForeignKey(order => order.OrderAddressId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<OrderDiscount>()
            .WithMany()
            .HasForeignKey(order => order.DiscountId)
            .OnDelete(DeleteBehavior.Restrict);


    }
}

using MatShop.Domain.ProductAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MatShop.Infrastructure.Persistent.EF.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(product => product.Id);

        builder.Property(product => product.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(product => product.Description)
            .HasMaxLength(4000)
            .IsRequired();

        builder.OwnsOne(product => product.Price, price =>
        {
            price.Property(value => value.RialValue)
                .HasColumnName("Price")
                .IsRequired();
        });

        builder.HasOne(product => product.Category)
            .WithMany(category => category.Products)
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(product => product.Specials)
            .WithOne()
            .HasForeignKey(specialization => specialization.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

using MatShop.Domain.ProductAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MatShop.Infrastructure.Persistent.EF.Configurations;

public class ProductSpecializationConfiguration : IEntityTypeConfiguration<ProductSpecialization>
{
    public void Configure(EntityTypeBuilder<ProductSpecialization> builder)
    {
        builder.ToTable("ProductSpecializations");

        builder.HasKey(specialization => specialization.Id);

        builder.Property(specialization => specialization.Key)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(specialization => specialization.Value)
            .HasMaxLength(1000)
            .IsRequired();
    }
}

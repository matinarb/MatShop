using MatShop.Domain.SliderAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MatShop.Infrastructure.Persistent.EF.Configurations;

public class SliderConfiguration : IEntityTypeConfiguration<Slider>
{
    public void Configure(EntityTypeBuilder<Slider> builder)
    {
        builder.ToTable("Sliders");

        builder.HasKey(slider => slider.Id);

        builder.Property(slider => slider.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(slider => slider.ImageName)
            .HasMaxLength(500)
            .IsRequired();

        builder.HasOne(slider => slider.Product)
            .WithMany()
            .HasForeignKey(slider => slider.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

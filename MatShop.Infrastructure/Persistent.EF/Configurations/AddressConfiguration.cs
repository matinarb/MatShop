using MatShop.Domain.UserAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MatShop.Infrastructure.Persistent.EF.Configurations;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("Addresses");

        builder.HasKey(address => address.Id);

        builder.Property(address => address.PostalCode)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(address => address.HouseNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(address => address.Province)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(address => address.City)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(address => address.HomeAddress)
            .HasMaxLength(1000)
            .IsRequired();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(address => address.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

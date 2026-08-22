using MatShop.Domain.UserAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MatShop.Infrastructure.Persistent.EF.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(user => user.Id);

        builder.Property(user => user.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(user => user.PasswordHash)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(user => user.VerifyCode)
            .HasMaxLength(20);

        builder.Property(user => user.RefreshToken)
            .HasMaxLength(1000);

        builder.OwnsOne(user => user.PhoneNumber, phoneNumber =>
        {
            phoneNumber.Property(value => value.Phone)
                .HasColumnName("PhoneNumber")
                .HasMaxLength(11)
                .IsRequired();

            phoneNumber.HasIndex(value => value.Phone)
                .IsUnique();
        });
    }
}

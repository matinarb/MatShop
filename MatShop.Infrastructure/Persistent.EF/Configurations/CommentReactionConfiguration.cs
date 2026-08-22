using MatShop.Domain.ProductCommentAgg;
using MatShop.Domain.UserAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MatShop.Infrastructure.Persistent.EF.Configurations;

public class CommentReactionConfiguration : IEntityTypeConfiguration<CommentReaction>
{
    public void Configure(EntityTypeBuilder<CommentReaction> builder)
    {
        builder.ToTable("CommentReactions");

        builder.HasKey(reaction => reaction.Id);

        builder.HasIndex(reaction => new { reaction.UserId, reaction.CommentId })
            .IsUnique();

        builder.HasOne(reaction => reaction.Comment)
            .WithMany()
            .HasForeignKey(reaction => reaction.CommentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(reaction => reaction.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

using System;
using MatShop.Domain.Shared;

namespace MatShop.Domain.ProductCommentAgg;

public class CommentReaction : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid CommentId { get; set; }
    public ProductComment? Comment { get; set; }
    public ReactionType Type { get; set; }


}

public enum ReactionType
{
    Like = 1,
    Dislike = 2
}

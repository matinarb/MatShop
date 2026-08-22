using System;
using MatShop.Domain.Shared;
using MatShop.Domain.Shared.Exceptions;
using MatShop.Domain.UserAgg;

namespace MatShop.Domain.ProductCommentAgg;

public class ProductComment : BaseEntity
{
    public required string Content { get; set; }
    public int LikesCount { get; set; }
    public int DislikesCount { get; set; }

    #region relations
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public Guid ProductId { get; set; }

    #endregion

}

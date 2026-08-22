using MatShop.Application.DTO.ProductComments;
using MatShop.Domain.ProductCommentAgg;

namespace MatShop.Application.Mappers;


public static class ProductCommentMapper
{
    public static CommentDto MapTo(ProductComment comment)
    {
        return new CommentDto
        {
            Id = comment.Id,
            Content = comment.Content,
            LikesCount = comment.LikesCount,
            DislikesCount = comment.DislikesCount,
            UserId = comment.UserId,
            User = comment.User != null ? UserMapper.MapTo(comment.User) : null,
            ProductId = comment.ProductId
        };
    }

    public static ProductComment MapTo(CreateCommentDto dto, Guid userId)
    {
        return new ProductComment
        {
            Content = dto.Text,
            ProductId = dto.ProductId,
            UserId = userId,
            LikesCount = 0,
            DislikesCount = 0
        };
    }

    // Update existing entity with EditCommentDto
    public static ProductComment MapTo(ProductComment comment, EditCommentDto dto)
    {
        comment.Content = dto.Text;
        return comment;
    }
}


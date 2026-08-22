using System;
using MatShop.Application.DTO.Users;

namespace MatShop.Application.DTO.ProductComments;

public class CommentDto
{
    public Guid Id { get; set; }
    public string Content { get; set; }="";
    public int LikesCount { get; set; }
    public int DislikesCount { get; set; }

    public Guid UserId { get; set; }
    public UserDto? User { get; set; }
    public Guid ProductId { get; set; }
}

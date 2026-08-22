using System;
using System.ComponentModel.DataAnnotations;

namespace MatShop.Application.DTO.ProductComments;

public class CommentPaginationParam
{
    [Required]
    public Guid ProductId { get; set; }
    public int PageId { get; set; }
    public int Take { get; set; }
}

using System;

namespace MatShop.Application.DTO.Products;

public class ProductPaginationParam
{
    public int PageId { get; set; }
    public int Take { get; set; }
    public string SearchQuery { get; set; }="";
    public Guid? CategoryId { get; set; }
}

using System;
using MatShop.Domain.CategoryAgg;
using MatShop.Domain.OrderAgg;
using MatShop.Domain.ProductCommentAgg;
using MatShop.Domain.Shared;
using MatShop.Domain.Shared.Exceptions;
using MatShop.Domain.Shared.ValueObject;

namespace MatShop.Domain.ProductAgg;

public class Product : BaseEntity
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required Money Price { get; set; }
    public required int Quantity { get; set; }

    #region Relations
    public required Guid CategoryId { get; set; }
    public Category? Category { get; set; }
    public ICollection<ProductImage>? ProductImages { get; set; }
    public ICollection<ProductComment>? Comments { get; set; }
    public ICollection<ProductSpecialization>? Specials { get; set; }
    #endregion

}

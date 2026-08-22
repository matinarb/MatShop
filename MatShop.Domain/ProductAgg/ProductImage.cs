using System;
using MatShop.Domain.Shared;
using MatShop.Domain.Shared.Exceptions;
using MatShop.Domain.Shared.ValueObject;

namespace MatShop.Domain.ProductAgg;

public class ProductImage : BaseEntity
{
    
    public required string ImageName { get; set; }

    #region Relations
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
    #endregion

    
}

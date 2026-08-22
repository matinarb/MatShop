using System;
using MatShop.Domain.Shared;
using MatShop.Domain.Shared.Exceptions;

namespace MatShop.Domain.ProductAgg;

public class ProductSpecialization:BaseEntity
{
    public Guid ProductId { get; set; }
    public required string Key { get; set; }
    public required string Value { get; set; }
    
}

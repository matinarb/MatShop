using System;
using MatShop.Application.DTO.Categories;
using MatShop.Domain.Shared.ValueObject;

namespace MatShop.Application.DTO.Products;

public class ProductDto
{
    public required Guid Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required Money Price { get; set; }
    public int Quantity { get; set; }
    
    public CategoryDto? Category { get; set; }
    public List<ProductImageDto>? ProductImages { get; set; }
    public List<ProductSpecializationDto>? Specials { get; set; }
}

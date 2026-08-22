using System;
using MatShop.Application.DTO.Products;

namespace MatShop.Application.DTO.Categories;

public class CategoryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public Guid? ParentId { get; set; }
    public required string Slug { get; set; }
    public string? MetaTag { get; set; }
    public string? MetaDescription { get; set; }

    public CategoryDto? Parent { get; set; } 
    public List<CategoryDto>? SubCategories { get; set; }
}

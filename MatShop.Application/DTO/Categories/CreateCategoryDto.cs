using System;
using System.ComponentModel.DataAnnotations;

namespace MatShop.Application.DTO.Categories;

public class CreateCategoryDto
{
    [Required(ErrorMessage = "Title is empty")]
    public string Title { get; set; } = "";
    public Guid? ParentId { get; set; }
    public string? MetaTag { get; set; }
    public string? MetaDescription { get; set; }
}

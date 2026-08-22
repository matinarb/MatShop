using System;
using MatShop.Domain.ProductAgg;
using MatShop.Domain.Shared;
using MatShop.Domain.Shared.Exceptions;
using MatShop.Domain.Shared.ValueObject;

namespace MatShop.Domain.CategoryAgg;

public class Category : BaseEntity
{
    public required string Title { get; set; }
    public required string Slug { get; set; }
    public string? MetaTag { get; set; }
    public string? MetaDescription { get; set; }

    #region Relations
    public Guid? ParentId { get; set; }
    public Category? ParentCategory { get; set; }
    public ICollection<Category> SubCategories { get; set; }= new List<Category>(); 
    public ICollection<Product> Products { get; set; }= new List<Product>(); 
    #endregion


}


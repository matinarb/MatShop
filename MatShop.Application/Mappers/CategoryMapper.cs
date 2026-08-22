
using MatShop.Application.DTO.Categories;
using MatShop.Application.Utilities;
using MatShop.Domain.CategoryAgg;

namespace MatShop.Application.Mappers;

public static class CategoryMapper
{
    public static Category MapTo(CreateCategoryDto addCategoryDto)
    {
        return new Category()
        {
            ParentId = addCategoryDto.ParentId,
            Title = addCategoryDto.Title,
            Slug = addCategoryDto.Title.toSlug(),
            MetaTag = addCategoryDto.MetaTag,
            MetaDescription = addCategoryDto.MetaDescription,
        };
    }

    public static Category MapTo(EditCategoryDto editCategoryDto, Category category)
    {
        category.Title = editCategoryDto.Title;
        category.Slug = editCategoryDto.Title.toSlug();
        category.MetaTag = editCategoryDto.MetaTag;
        category.MetaDescription = editCategoryDto.MetaDescription;

        return category;
    }

    public static CategoryDto MapTo(Category c)
    {
        return new CategoryDto()
        {
            Id = c.Id,
            ParentId = c.ParentId,
            Title = c.Title,
            Slug = c.Slug,
            MetaTag = c.MetaTag,
            MetaDescription = c.MetaDescription,
            Parent = c.ParentCategory != null ? MapTo(c.ParentCategory) : null,
            SubCategories = c.SubCategories?.Select(s => MapTo(s)).ToList()
        };
    }
}
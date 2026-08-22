using System;
using MatShop.Application.DTO.Categories;
using MatShop.Application.Utilities;

namespace MatShop.Application.Services.Categories;

public interface ICategoryService
{
    Task<OperationResult<CategoryDto>> AddCategory(CreateCategoryDto dto);
    Task<OperationResult> EditCategory(Guid id, EditCategoryDto dto);
    Task<OperationResult> DeleteCategory(Guid id);
    Task<OperationResult<List<CategoryDto>>> GetAllCategories();
    Task<OperationResult<CategoryDto>> GetCategoryById(Guid id);

}


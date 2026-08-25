using System;
using MatShop.Application.DTO.Categories;
using MatShop.Application.Mappers;
using MatShop.Application.Utilities;
using MatShop.Domain.CategoryAgg;
using MatShop.Domain.Repository;

namespace MatShop.Application.Services.Categories;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }
    public async Task<OperationResult<CategoryDto>> AddCategory(CreateCategoryDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                return OperationResult<CategoryDto>.BadRequest("نام نمیتواند خالی باشد");

            if (dto.ParentId.HasValue)
            {
                var parent = await _categoryRepository.GetCategoryBy(dto.ParentId.Value);
                if (parent == null)
                    return OperationResult<CategoryDto>.NotFound("دسته بندی یافت نشد");
            }

            var category = CategoryMapper.MapTo(dto);

            _categoryRepository.AddCategory(category);
            await _categoryRepository.SaveChanges();

            return OperationResult<CategoryDto>.Success(CategoryMapper.MapTo(category));
        }
        catch (Exception ex)
        {
            return OperationResult<CategoryDto>.Error(ex.Message);
        }
    }

    public async Task<OperationResult> EditCategory(Guid id, EditCategoryDto dto)
    {
        try
        {
            var category = await _categoryRepository.GetCategoryBy(id);
            if (category == null)
                return OperationResult.NotFound("دسته بندی پیدا نشد");

            if (string.IsNullOrWhiteSpace(dto.Title))
                return OperationResult.BadRequest("نام نمیتواند خالی باشد");

            if (dto.ParentId.HasValue)
            {
                if (dto.ParentId.Value == id)
                    return OperationResult.BadRequest("دسته بندی نمیتواند زیرگروه خودش باشد");

                var parent = await _categoryRepository.GetCategoryBy(dto.ParentId.Value);
                if (parent == null)
                    return OperationResult.NotFound("دسته بندی پیدا نشد");
            }

            category = CategoryMapper.MapTo(dto, category);

            _categoryRepository.EditCategory(category);
            await _categoryRepository.SaveChanges();

            return OperationResult.Success();
        }
        catch (Exception ex)
        {
            return OperationResult.Error(ex.Message);
        }
    }

    public async Task<OperationResult> DeleteCategory(Guid id)
    {
        try
        {
            var category = await _categoryRepository.GetCategoryBy(id);
            if (category == null)
                return OperationResult.NotFound();

            _categoryRepository.DeleteCategory(category);
            await _categoryRepository.SaveChanges();

            return OperationResult.Success();
        }
        catch (Exception ex)
        {
            return OperationResult.Error(ex.Message);
        }
    }

    public async Task<OperationResult<List<CategoryDto>>> GetAllCategories()
    {
        var categories = await _categoryRepository.GetCategories();
        return OperationResult<List<CategoryDto>>.Success(categories.Select(c => CategoryMapper.MapTo(c)).ToList());
    }

    public async Task<OperationResult<CategoryDto>> GetCategoryById(Guid id)
    {
        var category = await _categoryRepository.GetCategoryBy(id);
        if (category == null)
            return OperationResult<CategoryDto>.NotFound("دسته بندی پیدا نشد");

        return OperationResult<CategoryDto>.Success(CategoryMapper.MapTo(category));
    }
}


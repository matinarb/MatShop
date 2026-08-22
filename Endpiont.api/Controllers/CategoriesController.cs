using Endpiont.api.Common;
using MatShop.Application.DTO.Categories;
using MatShop.Application.Services.Categories;
using MatShop.Application.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Endpiont.api.Controllers;

[Route("api/[controller]")]
public class CategoriesController : BaseController
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<ActionResult<OperationResult<List<CategoryDto>>>> GetAllCategories()
    {
        var categories = await _categoryService.GetAllCategories();
        return ToActionResult(categories);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OperationResult<CategoryDto>>> GetCategoryById(Guid id)
    {
        var category = await _categoryService.GetCategoryById(id);
        return ToActionResult(category);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<OperationResult<CategoryDto>>> AddCategory([FromBody] CreateCategoryDto dto)
    {
        var category = await _categoryService.AddCategory(dto);

        if (category.Status == OperationResultStatus.Success && category.Data is not null)
        {
            return ToCreatedActionResult(
                category,
                nameof(GetCategoryById),
                new { id = category.Data.Id });
        }

        return ToActionResult(category);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<OperationResult>> EditCategory(Guid id, [FromBody] EditCategoryDto dto)
    {
        var category = await _categoryService.EditCategory(id, dto);
        return ToActionResult(category);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<OperationResult>> DeleteCategory(Guid id)
    {
        var result = await _categoryService.DeleteCategory(id);
        return ToActionResult(result);
    }
}

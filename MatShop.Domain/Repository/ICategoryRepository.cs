using System;
using MatShop.Domain.CategoryAgg;

namespace MatShop.Domain.Repository;

public interface ICategoryRepository
{
    Task AddCategory(Category c);
    Task EditCategory(Category c);
    Task DeleteCategory(Guid id);

    Task<List<Category>> GetCategories();
    Task<List<Category>> GetSubCategories(Guid cid);
    Task<Category?> GetCategoryBy(Guid id);
    Task Save();
}

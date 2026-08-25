using System;
using MatShop.Domain.CategoryAgg;

namespace MatShop.Domain.Repository;

public interface ICategoryRepository
{
    Category AddCategory(Category c);
    void EditCategory(Category c);
    void DeleteCategory(Category c);
    Task SaveChanges();

    Task<List<Category>> GetCategories();
    Task<List<Category>> GetSubCategories(Guid cid);
    Task<Category?> GetCategoryBy(Guid id);

}

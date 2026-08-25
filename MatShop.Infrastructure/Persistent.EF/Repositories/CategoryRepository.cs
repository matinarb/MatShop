using MatShop.Domain.CategoryAgg;
using MatShop.Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace MatShop.Infrastructure.Persistent.EF.Repositories;

public class CategoryRepository(AppDbContext context) : ICategoryRepository
{
    public Category AddCategory(Category category)
    {
        context.Categories.Add(category);
        return category;
    }

    public void EditCategory(Category category)
    {
        context.Categories.Update(category);
    }

    public void DeleteCategory(Category category)
    {
        context.Categories.Remove(category);
    }

    public Task SaveChanges()
    {
        return context.SaveChangesAsync();
    }

    public async Task<List<Category>> GetCategories()
    {
        return await context.Categories
            .AsNoTracking()
            .Include(category => category.ParentCategory)
            .Include(category => category.SubCategories)
            .OrderBy(category => category.Title)
            .ToListAsync();
    }

    public async Task<List<Category>> GetSubCategories(Guid categoryId)
    {
        return await context.Categories
            .AsNoTracking()
            .Where(category => category.ParentId == categoryId)
            .OrderBy(category => category.Title)
            .ToListAsync();
    }

    public async Task<Category?> GetCategoryBy(Guid id)
    {
        return await context.Categories
            .AsNoTracking()
            .Include(category => category.ParentCategory)
            .Include(category => category.SubCategories)
            .Include(category => category.Products)
                .ThenInclude(product => product.ProductImages)
            .Include(category => category.Products)
                .ThenInclude(product => product.Specials)
            .FirstOrDefaultAsync(category => category.Id == id);
    }


}

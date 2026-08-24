using MatShop.Domain.CategoryAgg;
using MatShop.Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace MatShop.Infrastructure.Persistent.EF.Repositories;

public class CategoryRepository(AppDbContext context) : ICategoryRepository
{
    public async Task AddCategory(Category category)
    {
        await context.Categories.AddAsync(category);
        await context.SaveChangesAsync();
    }

    public async Task EditCategory(Category category)
    {
        context.Categories.Update(category);
        await context.SaveChangesAsync();
    }

    public async Task DeleteCategory(Guid id)
    {
        var category = await context.Categories.FindAsync(id);
        if (category == null)
            return;

        context.Categories.Remove(category);
        await context.SaveChangesAsync();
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

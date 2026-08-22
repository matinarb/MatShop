using MatShop.Domain.ProductAgg;
using MatShop.Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace MatShop.Infrastructure.Persistent.EF.Repositories;

public class ProductRepository(AppDbContext context) : IProductRepository
{
    public Task<List<Product>> GetProductsByFilter(
        int skip,
        int take,
        string searchQuery,
        Guid? categoryId)
    {
        return ApplyFilter(searchQuery, categoryId)
            .AsNoTracking()
            .Include(product => product.Category)
            .Include(product => product.ProductImages)
            .Include(product => product.Specials)
            .AsSplitQuery()
            .OrderByDescending(product => product.CreationDate)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public Task<int> GetFilteredCount(string searchQuery, Guid? categoryId)
    {
        return ApplyFilter(searchQuery, categoryId).CountAsync();
    }

    public Task<Product?> GetProductById(Guid id)
    {
        return context.Products
            .Include(product => product.Category)
            .Include(product => product.ProductImages)
            .Include(product => product.Specials)
            .FirstOrDefaultAsync(product => product.Id == id);
    }

    public Task<ProductSpecialization?> GetSpecialById(Guid id)
    {
        return context.ProductSpecializations
            .FirstOrDefaultAsync(specialization => specialization.Id == id);
    }

    public Task Update(Product product)
    {
        context.Products.Update(product);
        return Task.CompletedTask;
    }

    public async Task Remove(Guid id)
    {
        var product = await context.Products.FindAsync(id);
        if (product != null)
            context.Products.Remove(product);
    }

    public async Task Add(Product product)
    {
        await context.Products.AddAsync(product);
    }

    public async Task AddProductImage(ProductImage productImage)
    {
        await context.ProductImages.AddAsync(productImage);
    }

    public async Task RemoveProductImage(Guid id)
    {
        var productImage = await context.ProductImages.FindAsync(id);
        if (productImage != null)
            context.ProductImages.Remove(productImage);
    }

    public async Task AddSpecial(ProductSpecialization specialization)
    {
        await context.ProductSpecializations.AddAsync(specialization);
    }

    public Task UpdateSpecial(ProductSpecialization specialization)
    {
        context.ProductSpecializations.Update(specialization);
        return Task.CompletedTask;
    }

    public async Task RemoveSpecial(Guid id)
    {
        var specialization = await context.ProductSpecializations.FindAsync(id);
        if (specialization != null)
            context.ProductSpecializations.Remove(specialization);
    }

    public Task Save()
    {
        return context.SaveChangesAsync();
    }

    public Task<bool> IsProductExist(Guid id)
    {
        return context.Products.AnyAsync(product => product.Id == id);
    }

    private IQueryable<Product> ApplyFilter(string searchQuery, Guid? categoryId)
    {
        var query = context.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchQuery))
            query = query.Where(product =>
                product.Title.Contains(searchQuery) ||
                product.Description.Contains(searchQuery));

        if (categoryId != Guid.Empty && categoryId != null)
            query = query.Where(product => product.CategoryId == categoryId);

        return query;
    }

    public Task<ProductImage?> GetProductImageById(Guid id)
    {
        return context.ProductImages.FirstOrDefaultAsync(i => i.Id == id);
    }

}

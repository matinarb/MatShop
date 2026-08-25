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

    public void Update(Product product)
    {
        context.Products.Update(product);
    }

    public void Remove(Product product)
    {
        context.Products.Remove(product);
    }

    public Product Add(Product product)
    {
        context.Products.Add(product);
        return product;
    }

    public ProductImage AddProductImage(ProductImage productImage)
    {
        context.ProductImages.Add(productImage);
        return productImage;
    }

    public void RemoveProductImage(ProductImage productImage)
    {
        context.ProductImages.Remove(productImage);
    }

    public ProductSpecialization AddSpecial(ProductSpecialization specialization)
    {
        context.ProductSpecializations.Add(specialization);
        return specialization;
    }

    public void UpdateSpecial(ProductSpecialization specialization)
    {
        context.ProductSpecializations.Update(specialization);
    }

    public void RemoveSpecial(ProductSpecialization specialization)
    {
        context.ProductSpecializations.Remove(specialization);
    }

    public Task SaveChanges()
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

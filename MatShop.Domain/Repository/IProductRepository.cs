using System;
using MatShop.Domain.ProductAgg;

namespace MatShop.Domain.Repository;

public interface IProductRepository
{
    Task<List<Product>> GetProductsByFilter(int skip, int take, string SearchQuery, Guid? CategoryId); 
    Task<int> GetFilteredCount(string SearchQuery, Guid? CategoryId);
    Task<Product?> GetProductById(Guid id);
    Task<ProductSpecialization?> GetSpecialById(Guid id);
    Task<ProductImage?> GetProductImageById(Guid id);
    
    Task Update(Product p);
    Task Remove(Guid id);
    Task Add(Product p);
    Task AddProductImage(ProductImage pi);
    Task RemoveProductImage(Guid id);
    Task AddSpecial(ProductSpecialization pi);
    Task UpdateSpecial(ProductSpecialization pi);
    Task RemoveSpecial(Guid id);
    Task Save();
    Task<bool> IsProductExist(Guid id);
}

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
    
    void Update(Product p);
    void Remove(Product p);
    Product Add(Product p);
    ProductImage AddProductImage(ProductImage pi);
    void RemoveProductImage(ProductImage pi);
    ProductSpecialization AddSpecial(ProductSpecialization pi);
    void UpdateSpecial(ProductSpecialization pi);
    void RemoveSpecial(ProductSpecialization pi);
    Task SaveChanges();
    Task<bool> IsProductExist(Guid id);
}

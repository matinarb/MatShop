using System;
using MatShop.Application.DTO.Products;
using MatShop.Application.Utilities;

namespace MatShop.Application.Services.Products;

public interface IProductService
{
    // Queries
    Task<OperationResult<BasePagination<ProductDto>>> GetProductsByFilter(ProductPaginationParam param);
    Task<OperationResult<ProductDto>> GetProductById(Guid id);

    // Actions
    Task<OperationResult<ProductDto>> CreateProduct(CreateProductDto dto);
    Task<OperationResult> UpdateProduct(Guid pid, UpdateProductDto dto);
    Task<OperationResult> DeleteProduct(Guid pid);
    Task<OperationResult> AddImage(AddProductImageDto dto);
    Task<OperationResult> RemoveImage(Guid id);
    Task<OperationResult> AddSpecial(AddSpecialDto dto);
    Task<OperationResult> UpdateSpecial(Guid sid, UpdateSpecialDto dto);
    Task<OperationResult> DeleteSpecial(Guid sid);

    
}

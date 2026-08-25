using MatShop.Application.DTO.Products;
using MatShop.Application.Mappers;
using MatShop.Application.Services.FileManager;
using MatShop.Application.Utilities;
using MatShop.Domain.Repository;

namespace MatShop.Application.Services.Products;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IFileManager _fileManager;

    public ProductService(IProductRepository productRepository, IFileManager fileManager)
    {
        _fileManager = fileManager;
        _productRepository = productRepository;
    }

    public async Task<OperationResult<BasePagination<ProductDto>>> GetProductsByFilter(ProductPaginationParam param)
    {
        param.PageId = param.PageId <= 0 ? 1 : param.PageId;
        param.Take = param.Take <= 0 ? 10 : param.Take;

        var pagination = new BasePagination<ProductDto>();

        var count = await _productRepository.GetFilteredCount(param.SearchQuery, param.CategoryId);
        pagination.GeneratePaging(count, param.Take, param.PageId);

        var products = await _productRepository.GetProductsByFilter(
            pagination.Skip,
            pagination.Take,
            param.SearchQuery,
            param.CategoryId);

        pagination.Data = products.Select(ProductMapper.MapTo).ToList();

        return OperationResult<BasePagination<ProductDto>>.Success(pagination);
    }

    public async Task<OperationResult<ProductDto>> GetProductById(Guid id)
    {
        var product = await _productRepository.GetProductById(id);
        if (product == null)
            return OperationResult<ProductDto>.NotFound("محصول یافت نشد");

        return OperationResult<ProductDto>.Success(ProductMapper.MapTo(product));
    }

    public async Task<OperationResult<ProductDto>> CreateProduct(CreateProductDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return OperationResult<ProductDto>.Error("عنوان محصول الزامی است");

        var product = ProductMapper.MapTo(dto);
        _productRepository.Add(product);
        await _productRepository.SaveChanges();

        return OperationResult<ProductDto>.Success(ProductMapper.MapTo(product));
    }

    public async Task<OperationResult> UpdateProduct(Guid productId, UpdateProductDto dto)
    {
        var product = await _productRepository.GetProductById(productId);
        if (product == null)
            return OperationResult.NotFound("محصول یافت نشد");

        ProductMapper.MapTo(product, dto);
        _productRepository.Update(product);
        await _productRepository.SaveChanges();

        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteProduct(Guid productId)
    {
        var product = await _productRepository.GetProductById(productId);
        if (product == null)
            return OperationResult.NotFound("محصول یافت نشد");

        _productRepository.Remove(product);
        await _productRepository.SaveChanges();

        return OperationResult.Success();
    }

    public async Task<OperationResult> AddImage(AddProductImageDto dto)
    {
        var product = await _productRepository.GetProductById(dto.ProductId);
        if (product == null)
            return OperationResult.NotFound("محصول یافت نشد");

        var image = ProductMapper.MapTo(dto);
        _productRepository.AddProductImage(image);
        await _productRepository.SaveChanges();

        return OperationResult.Success();
    }

    public async Task<OperationResult> RemoveImage(Guid imageId)
    {
        var image = await _productRepository.GetProductImageById(imageId);
        if (image == null)
            return OperationResult.NotFound("تصویر یافت نشد");

        await _fileManager.DeleteFile(image.ImageName,Directories.ProductImg);
        _productRepository.RemoveProductImage(image);
        await _productRepository.SaveChanges();

        return OperationResult.Success();
    }

    public async Task<OperationResult> AddSpecial(AddSpecialDto dto)
    {
        var product = await _productRepository.GetProductById(dto.ProductId);
        if (product == null)
            return OperationResult.NotFound("محصول یافت نشد");

        var special = ProductMapper.MapTo(dto);
        _productRepository.AddSpecial(special);
        await _productRepository.SaveChanges();

        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateSpecial(Guid specialId, UpdateSpecialDto dto)
    {
        var special = await _productRepository.GetSpecialById(specialId);
        if (special == null)
            return OperationResult.NotFound("تخفیف ویژه یافت نشد");

        var updatedSpecial = ProductMapper.MapTo(special, dto);
        _productRepository.UpdateSpecial(updatedSpecial);
        await _productRepository.SaveChanges();

        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteSpecial(Guid specialId)
    {
        var special = await _productRepository.GetSpecialById(specialId);
        if (special == null)
            return OperationResult.NotFound("تخفیف ویژه یافت نشد");

        _productRepository.RemoveSpecial(special);
        await _productRepository.SaveChanges();

        return OperationResult.Success();
    }
}

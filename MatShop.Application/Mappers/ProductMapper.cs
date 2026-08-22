
using MatShop.Application.DTO.Products;
using MatShop.Domain.ProductAgg;
using MatShop.Domain.Shared.ValueObject;

namespace MatShop.Application.Mappers;

public static class ProductMapper
{
    // Product
    public static ProductDto MapTo(Product p)
    {
        return new ProductDto()
        {
            Id = p.Id,
            Title = p.Title,
            Price = p.Price,
            Description = p.Description,
            ProductImages = p.ProductImages?.Select(p => MapTo(p)).ToList(),
            Specials = p.Specials?.Select(s => MapTo(s)).ToList(),
            Category = p.Category!=null ?CategoryMapper.MapTo(p.Category):null,
            Quantity = p.Quantity
        };
    }

    public static Product MapTo(CreateProductDto dto)
    {
        return new Product()
        {
            Title = dto.Title,
            Description = dto.Description,
            Price = Money.FromRial(dto.RialPrice),
            CategoryId = dto.CategoryId,
            Quantity = dto.Quantity
        };
    }

    public static Product MapTo(Product p, UpdateProductDto dto)
    {
        p.Title = dto.Title;
        p.Description = dto.Description;
        p.Price = Money.FromRial(dto.RialPrice);
        p.CategoryId = dto.CategoryId;
        p.Quantity = dto.Quantity;
        return p;
    }

    // Product Image
    public static ProductImageDto MapTo(ProductImage p)
    {
        return new ProductImageDto()
        {
            Id = p.Id,
            ImageName = p.ImageName,

        };
    }

    public static ProductImage MapTo(AddProductImageDto dto)
    {
        return new ProductImage()
        {
            ImageName = dto.ImageName,
            ProductId = dto.ProductId

        };
    }
    // specials
    public static ProductSpecializationDto MapTo(ProductSpecialization p)
    {
        return new ProductSpecializationDto()
        {
            Key = p.Key,
            Value = p.Value,
            ProductId = p.ProductId
        };
    }
    public static ProductSpecialization MapTo(AddSpecialDto dto)
    {
        return new ProductSpecialization()
        {
            Key = dto.Key,
            Value = dto.Value,
            ProductId = dto.ProductId
        };
    }
    public static ProductSpecialization MapTo(ProductSpecialization p, UpdateSpecialDto dto)
    {
        p.Key = dto.Key;
        p.Value = dto.Value;
        return p;
    }
}
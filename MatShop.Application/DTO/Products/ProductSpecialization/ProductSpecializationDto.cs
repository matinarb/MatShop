namespace MatShop.Application.DTO.Products;

public class ProductSpecializationDto
{
    public Guid ProductId { get; set; }
    public required string Key { get; set; }
    public required string Value { get; set; }
    
}
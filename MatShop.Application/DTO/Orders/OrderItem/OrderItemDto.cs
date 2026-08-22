using MatShop.Application.DTO.Products;
using MatShop.Domain.Shared.ValueObject;

namespace MatShop.Application.DTO.Orders;

public class OrderItemDto
{
    public Guid Id { get; set; }
    public ProductDto? Product { get; set; }
    public required Money Price { get; set; }
    public int Quantity { get; set; }
}
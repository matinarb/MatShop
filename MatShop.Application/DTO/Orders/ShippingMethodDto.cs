using MatShop.Domain.Shared.ValueObject;

namespace MatShop.Application.DTO.Orders;

public class ShippingMethodDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required Money Price { get; set; }
}
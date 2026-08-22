using System;
using MatShop.Domain.Shared.ValueObject;

namespace MatShop.Domain.OrderAgg;

public class ShippingMethod
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required Money Price { get; set; }
}

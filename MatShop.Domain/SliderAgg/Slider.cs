using System;
using MatShop.Domain.ProductAgg;
using MatShop.Domain.Shared;

namespace MatShop.Domain.SliderAgg;

public class Slider : BaseEntity
{
    public required string Title { get; set; }
    public required string ImageName { get; set; }
    public bool IsActive { get; set; } = false;
    public required Guid ProductId { get; set; }
    public Product? Product { get; set; }
}

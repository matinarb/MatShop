
using MatShop.Application.DTO.Products;

namespace MatShop.Application.DTO.Sliders;

public class SliderDto
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public required string ImageName { get; set; }
    public bool IsActive { get; set; }
    public ProductDto? Product { get; set; }
}
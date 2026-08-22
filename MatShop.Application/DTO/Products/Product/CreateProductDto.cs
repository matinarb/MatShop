using System;

namespace MatShop.Application.DTO.Products;

public class CreateProductDto
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int RialPrice { get; set; }
    public Guid CategoryId { get; set; }
    public int Quantity { get; set; }

}

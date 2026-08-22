using System;

namespace MatShop.Application.DTO.Products;

public class AddProductImageDto
{
    public required string ImageName { get; set; }

    public Guid ProductId { get; set; }
}

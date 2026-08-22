using System;
using System.ComponentModel.DataAnnotations;
using MatShop.Domain.Shared.ValueObject;

namespace MatShop.Application.DTO.Products;

public class UpdateProductDto
{
    public required string Title { get; set; }
    public int RialPrice { get; set; }
    public required string Description { get; set; }
    public Guid CategoryId { get; set; }
    public int Quantity { get; set; }
}

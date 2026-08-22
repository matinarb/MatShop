
using System.ComponentModel.DataAnnotations;

namespace MatShop.Application.DTO.Products;
public class AddSpecialDto
{
    [Required]
    public Guid ProductId { get; set; }
    [Required]
    [MaxLength(100)]
    public required string Key { get; set; }
    [Required]
    [MaxLength(100)]
    public required string Value { get; set; }
}
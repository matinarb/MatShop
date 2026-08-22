using System.ComponentModel.DataAnnotations;

namespace MatShop.Application.DTO.Sliders;

public class AddSliderDto
{
    [Required]
    public required string Title { get; set; }
    [Required]
    public required string ImageName { get; set; }
    [Required]
    public Guid ProductId { get; set; }
}
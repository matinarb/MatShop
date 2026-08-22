using System.ComponentModel.DataAnnotations;

namespace MatShop.Application.DTO.Sliders;

public class EditSliderDto
{
    [Required]
    public required string Title { get; set; }
    [Required]
    public required string ImageName { get; set; }
    public bool IsActive { get; set; } = false;
}
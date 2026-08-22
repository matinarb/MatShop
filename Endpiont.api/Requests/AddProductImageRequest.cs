using System.ComponentModel.DataAnnotations;

namespace Endpiont.api.Requests;

public class AddProductImageRequest
{
    [Required]
    public required IFormFile File { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace Endpiont.api.Requests;

public class AddProductImageRequest
{
    public Guid ProductId { get; set; }
    [Required]
    public required IFormFile File { get; set; }
}
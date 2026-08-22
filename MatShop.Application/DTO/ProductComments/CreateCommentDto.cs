namespace MatShop.Application.DTO.ProductComments;

public class CreateCommentDto
{
    public Guid ProductId { get; set; }
    public required string Text { get; set; }
}
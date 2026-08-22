namespace MatShop.Application.DTO.Users;

public class ResetPasswordDto
{
    public required string Password { get; set; }
    public required string Code { get; set; }
}
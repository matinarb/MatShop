namespace MatShop.Application.DTO.Users;

public class LoginByPasswordDto
{
    public required string PhoneNumber { get; set; }
    public required string Password { get; set; }
}
using MatShop.Domain.Shared.ValueObject;

namespace MatShop.Application.DTO.Users;

public class ForgetPasswordDto
{
    public required PhoneNumber PhoneNumber { get; set; }
}

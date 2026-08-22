using System;

namespace MatShop.Application.DTO.Users;

public class LoginByEmailDto
{
    public required string Email { get; set; }
    public required string Password { get; set; }

}

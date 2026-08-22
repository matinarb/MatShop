using System;
using MatShop.Domain.Shared.ValueObject;

namespace MatShop.Application.DTO.Users;

public class RegisterDto
{
    public required PhoneNumber PhoneNumber { get; set; }
    public required string Name { get; set; }
    public required string Password { get; set; }
}

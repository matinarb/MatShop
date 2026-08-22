using System;
using MatShop.Application.DTO.Orders;
using MatShop.Domain.Shared.ValueObject;

namespace MatShop.Application.DTO.Users;

public class AuthResponseDto
{
    public required string AccessToken { get; set; }
    public required string RefreshToken { get; set; }
    public required UserDto User { get; set; }
}
using System;
using MatShop.Application.DTO.Orders;
using MatShop.Domain.Shared.ValueObject;
using MatShop.Domain.UserAgg;

namespace MatShop.Application.DTO.Users;

public class UserDto
{
    public Guid Id { get; set; }
    public required PhoneNumber PhoneNumber { get; set; }
    public required string Name { get; set; }
    public bool IsVerified { get; set; }
    public List<OrderDto>? Orders { get; set; }
    public UserRole Role { get; set; }

}

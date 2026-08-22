using MatShop.Application.DTO.Users;
using MatShop.Domain.UserAgg;

namespace MatShop.Application.Mappers;

public static class UserMapper
{
    public static UserDto MapTo(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            PhoneNumber = user.PhoneNumber,
            Name = user.Name,
            IsVerified = user.IsVerified,
            Orders = user.Orders?.Select(OrderMapper.MapTo).ToList()
        };
    }

    public static User MapTo(RegisterDto dto, string passwordHash)
    {
        return new User
        {
            PhoneNumber = dto.PhoneNumber,
            Name = dto.Name,
            PasswordHash = passwordHash,
            IsVerified = false
        };
    }

    public static AddressDto MapTo(Address address)
    {
        return new AddressDto
        {
            Id = address.Id,
            UserId = address.UserId,
            PostalCode = address.PostalCode,
            HouseNumber = address.HouseNumber,
            Province = address.Province,
            City = address.City,
            HomeAddress = address.HomeAddress
        };
    }

    public static Address MapTo(AddAddressDto dto, Guid userId)
    {
        return new Address
        {
            UserId = userId,
            PostalCode = dto.PostalCode,
            HouseNumber = dto.HouseNumber,
            Province = dto.Province,
            City = dto.City,
            HomeAddress = dto.HomeAddress
        };
    }

    public static void MapTo(Address address, UpdateAddressDto dto)
    {
        address.PostalCode = dto.PostalCode;
        address.HouseNumber = dto.HouseNumber;
        address.Province = dto.Province;
        address.City = dto.City;
        address.HomeAddress = dto.HomeAddress;
    }
}


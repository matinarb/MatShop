using System;
using MatShop.Domain.Shared.ValueObject;
using MatShop.Domain.UserAgg;

namespace MatShop.Domain.Repository;

public interface IUserRepository
{
    // Queries
    Task<User?> GetById(Guid id);
    Task<User?> GetbyNumber(string number);
    Task<User?> GetbyRefreshToken(string refreshToken);
    Task<List<User>> GetUsers();
    Task<bool> IsExist(string phoneNumber);
    Task<bool> IsExist(Guid uid);
    Task<List<Address>> GetAddressByUserId(Guid uid);
    Task<Address?> GetAddressById(Guid id);

    // Actions
    Task<User> Add(User user);
    Task<User> Update(User user);
    Task<bool> Delete(User user);
    Task<Address> AddAddress(Address address);
    Task<Address> UpdateAddress(Address address);
    Task<bool> DeleteAddress(Address address);
    Task SaveChange();
}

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
    User Add(User user);
    void Update(User user);
    void Delete(User user);
    Address AddAddress(Address address);
    void UpdateAddress(Address address);
    void DeleteAddress(Address address);
    Task SaveChanges();
}

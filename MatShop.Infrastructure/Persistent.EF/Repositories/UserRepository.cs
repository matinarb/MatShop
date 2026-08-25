using MatShop.Domain.Repository;
using MatShop.Domain.UserAgg;
using Microsoft.EntityFrameworkCore;

namespace MatShop.Infrastructure.Persistent.EF.Repositories;

public class UserRepository(AppDbContext context) : IUserRepository
{
    public Task<User?> GetById(Guid id)
    {
        return context.Users
            .Include(user => user.Orders)
            .FirstOrDefaultAsync(user => user.Id == id);
    }

    public Task<User?> GetbyNumber(string number)
    {
        return context.Users
            .FirstOrDefaultAsync(user => user.PhoneNumber.Phone == number);
    }

    public Task<User?> GetbyRefreshToken(string refreshToken)
    {
        return context.Users
            .FirstOrDefaultAsync(user => user.RefreshToken == refreshToken);
    }

    public Task<List<User>> GetUsers()
    {
        return context.Users
            .AsNoTracking()
            .OrderByDescending(user => user.CreationDate)
            .ToListAsync();
    }

    public Task<bool> IsExist(string phoneNumber)
    {
        return context.Users.AnyAsync(user => user.PhoneNumber.Phone == phoneNumber);
    }

    public Task<bool> IsExist(Guid userId)
    {
        return context.Users.AnyAsync(user => user.Id == userId);
    }

    public Task<List<Address>> GetAddressByUserId(Guid userId)
    {
        return context.Addresses
            .AsNoTracking()
            .Where(address => address.UserId == userId)
            .OrderByDescending(address => address.CreationDate)
            .ToListAsync();
    }

    public Task<Address?> GetAddressById(Guid id)
    {
        return context.Addresses
            .FirstOrDefaultAsync(address => address.Id == id);
    }

    public User Add(User user)
    {
        context.Users.Add(user);
        return user;
    }

    public void Update(User user)
    {
        context.Users.Update(user);
    }

    public void Delete(User user)
    {
        context.Users.Remove(user);
    }

    public Address AddAddress(Address address)
    {
        context.Addresses.Add(address);
        return address;
    }

    public void UpdateAddress(Address address)
    {
        context.Addresses.Update(address);
    }

    public void DeleteAddress(Address address)
    {
        context.Addresses.Remove(address);
    }

    public Task SaveChanges()
    {
        return context.SaveChangesAsync();
    }
}

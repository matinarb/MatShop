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

    public async Task<User> Add(User user)
    {
        await context.Users.AddAsync(user);
        return user;
    }

    public Task<User> Update(User user)
    {
        context.Users.Update(user);
        return Task.FromResult(user);
    }

    public Task<bool> Delete(User user)
    {
        context.Users.Remove(user);
        return Task.FromResult(true);
    }

    public async Task<Address> AddAddress(Address address)
    {
        await context.Addresses.AddAsync(address);
        return address;
    }

    public Task<Address> UpdateAddress(Address address)
    {
        context.Addresses.Update(address);
        return Task.FromResult(address);
    }

    public Task<bool> DeleteAddress(Address address)
    {
        context.Addresses.Remove(address);
        return Task.FromResult(true);
    }

    public Task SaveChange()
    {
        return context.SaveChangesAsync();
    }
}

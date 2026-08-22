using System;

namespace MatShop.Domain.Shared.Services;

public interface IUserDomainService
{
    bool IsEmailExist(string email);
}

using System;

namespace MatShop.Domain.Shared.Services;

public interface IOrderDomainService
{
    bool IsProductExist(long id);
}

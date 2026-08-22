using System;

namespace MatShop.Domain.Shared;

public class BaseEntity
{
    public Guid Id { get; private set; }
    public DateTime CreationDate { get; private set;}

    public BaseEntity()
    {
        Id = Guid.NewGuid();
        CreationDate = DateTime.UtcNow;
    }
}

using System;
using MatShop.Domain.Shared;
using MatShop.Domain.Shared.Exceptions;

namespace MatShop.Domain.UserAgg;

public class Address : BaseEntity
{
    public Guid UserId { get; set; }
    public required string PostalCode { get; set; }
    public required string HouseNumber { get; set; }
    public required string Province { get; set; }
    public required string City { get; set; }
    public required string HomeAddress { get; set; }
}

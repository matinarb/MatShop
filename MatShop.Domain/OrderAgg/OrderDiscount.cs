
using MatShop.Domain.Shared;

namespace MatShop.Domain.OrderAgg;

public class OrderDiscount : BaseEntity
{
    public int Amount { get; set; }
    public required string DiscountCode { get; set; }
}
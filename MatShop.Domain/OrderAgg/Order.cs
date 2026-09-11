using MatShop.Domain.Shared;
using MatShop.Domain.Shared.ValueObject;
using MatShop.Domain.UserAgg;

namespace MatShop.Domain.OrderAgg;

public class Order : BaseEntity
{
    public DateTime? FinalizedAt { get; set; } 
    public OrderStatusType Status { get; set; } = OrderStatusType.Pending;
    public User? User { get; set; }
    public ShippingMethod? ShippingMethod { get; set; }
    public Address? OrderAddress { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = [];
    public Money? TotalPrice { get; set; }
    public string? Authority { get; set; }

    #region Relations
    public Guid UserId { get; set; }
    public Guid? DiscountId { get; set; }
    public int? ShippingMethodId { get; set; }
    public Guid? OrderAddressId { get; set; }
    #endregion
}

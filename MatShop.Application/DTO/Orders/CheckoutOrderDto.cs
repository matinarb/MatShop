using System.ComponentModel.DataAnnotations;

namespace MatShop.Application.DTO.Orders;

public class CheckoutOrderDto
{
    [Required]
    public Guid AddressId { get; set; }
    [Required]
    public int ShippingMethodId { get; set; }
    public Guid? DiscountId { get; set; }
}

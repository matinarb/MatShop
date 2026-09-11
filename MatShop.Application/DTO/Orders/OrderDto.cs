using System;
using MatShop.Application.DTO.Users;
using MatShop.Domain.OrderAgg;
using MatShop.Domain.UserAgg;

namespace MatShop.Application.DTO.Orders;

public class OrderDto
{
    public Guid Id { get; set; }
    public DateTime? FinalizedAt { get; set; }
    public OrderStatusType Status { get; set; } = OrderStatusType.Pending;
    public UserDto? User { get; set; }
    public ShippingMethodDto? ShippingMethod { get; set; }
    public AddressDto? OrderAddress { get; set; }
    public ICollection<OrderItemDto> OrderItems { get; set; } = [];

    
}

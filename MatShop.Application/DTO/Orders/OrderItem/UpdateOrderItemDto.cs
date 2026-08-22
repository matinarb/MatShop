using System;

namespace MatShop.Application.DTO.Orders;

public class UpdateOrderItemDto
{
    public int Quantity { get; set; }
    public Guid ProductId { get; set; }
    
}

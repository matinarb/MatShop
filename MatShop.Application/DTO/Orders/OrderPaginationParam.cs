using System;
using MatShop.Domain.OrderAgg;

namespace MatShop.Application.DTO.Orders;

public class OrderPaginationParam
{
    public int PageId { get; set; } = 1;
    public int Take { get; set; }
    public Guid? UserId { get; set; }
    public OrderStatusType StatusType { get; set; }
}

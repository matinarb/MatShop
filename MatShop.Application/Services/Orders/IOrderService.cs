using System;
using MatShop.Application.DTO.Orders;
using MatShop.Application.Utilities;
using MatShop.Domain.OrderAgg;

namespace MatShop.Application.Services.Orders;

public interface IOrderService
{
    Task<OperationResult> UpdateOrderItem(Guid uid, UpdateOrderItemDto dto);
    Task<OperationResult> RemoveOrderItem(Guid uid, Guid productId);
    Task<OperationResult> Checkout(Guid uid, CheckoutOrderDto dto);
    Task<OperationResult> CancelOrder(Guid uid, Guid id);


    Task<OperationResult<BasePagination<OrderDto>>> GetOrdersByFilter(OrderPaginationParam p);
    Task<OperationResult<OrderDto>> GetOrderById(Guid uid, Guid id);
    Task<OperationResult<OrderDto>> GetPendingOrder(Guid userId);
}

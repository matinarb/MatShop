using System;
using MatShop.Domain.OrderAgg;

namespace MatShop.Domain.Repository;

public interface IOrderRepository
{
    // Queries
    Task<List<Order>> GetOrders(int skip, int take, Guid? uid, OrderStatusType type);
    Task<Order?> GetOrderById(Guid id);
    Task<Order?> GetPendingOrder(Guid userId);
    Task<bool> IsOrderExist(Guid id);
    Task<int> GetOrdersCount(Guid? uid, OrderStatusType type);
    
    // Order
    Task Update(Order o);
    Task Remove(Guid id);
    Task<Order> Add(Order o);
    
    // Order Item
    Task AddOrderItem(OrderItem oi);
    Task UpdateOrderItem(OrderItem oi);
    Task RemoveOrderItem(Guid id);
    
    Task Save();
}

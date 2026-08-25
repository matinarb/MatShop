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
    void Update(Order o);
    void Remove(Order o);
    Order Add(Order o);
    
    // Order Item
    void AddOrderItem(OrderItem oi);
    void UpdateOrderItem(OrderItem oi);
    void RemoveOrderItem(OrderItem oi);
    
    Task SaveChanges();
}

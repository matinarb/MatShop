using MatShop.Domain.OrderAgg;
using MatShop.Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace MatShop.Infrastructure.Persistent.EF.Repositories;

public class OrderRepository(AppDbContext context) : IOrderRepository
{
    public Task<List<Order>> GetOrders(
        int skip,
        int take,
        Guid? userId,
        OrderStatusType type)
    {
        return ApplyFilter(userId, type)
            .AsNoTracking()
            .Include(order => order.User)
            .Include(order => order.ShippingMethod)
            .Include(order => order.OrderAddress)
            .Include(order => order.OrderItems)
                .ThenInclude(item => item.Product)
            .OrderByDescending(order => order.CreationDate)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public Task<Order?> GetOrderById(Guid id)
    {
        return IncludeOrderDetails(context.Orders)
            .AsNoTracking()
            .FirstOrDefaultAsync(order => order.Id == id);
    }

    public Task<Order?> GetPendingOrder(Guid userId)
    {
        return IncludeOrderDetails(context.Orders)
            .AsNoTracking()
            .FirstOrDefaultAsync(order =>
                order.UserId == userId &&
                order.Status == OrderStatusType.Pending);
    }

    public Task<bool> IsOrderExist(Guid id)
    {
        return context.Orders.AnyAsync(order => order.Id == id);
    }

    public Task<int> GetOrdersCount(Guid? userId, OrderStatusType type)
    {
        return ApplyFilter(userId, type).CountAsync();
    }

    public void Update(Order order)
    {
        context.Orders.Update(order);
    }

    public void Remove(Order order)
    {
        context.Orders.Remove(order);
    }

    public Order Add(Order order)
    {
        context.Orders.Add(order);
        return order;
    }

    public void AddOrderItem(OrderItem orderItem)
    {
        context.OrderItems.Add(orderItem);
    }

    public void UpdateOrderItem(OrderItem orderItem)
    {
        context.OrderItems.Update(orderItem);
    }

    public void RemoveOrderItem(OrderItem orderItem)
    {
        context.OrderItems.Remove(orderItem);
    }

    public Task SaveChanges()
    {
        return context.SaveChangesAsync();
    }

    private IQueryable<Order> ApplyFilter(Guid? userId, OrderStatusType type)
    {
        var query = context.Orders.AsQueryable();

        if (userId.HasValue && userId.Value != Guid.Empty)
            query = query.Where(order => order.UserId == userId);

        query = query.Where(order => order.Status == type);

        return query;
    }

    private static IQueryable<Order> IncludeOrderDetails(IQueryable<Order> query)
    {
        return query
            .Include(order => order.User)
            .Include(order => order.ShippingMethod)
            .Include(order => order.OrderAddress)
            .Include(order => order.OrderItems)
                .ThenInclude(item => item.Product);
    }
}

using MatShop.Application.DTO.Orders;
using MatShop.Domain.OrderAgg;
using MatShop.Domain.Shared.ValueObject;

namespace MatShop.Application.Mappers;

public static class OrderMapper
{
    // Order
    public static OrderDto MapTo(Order o)
    {
        return new OrderDto()
        {
            Id = o.Id,
            FinalizedAt = o.FinalizedAt,
            Status = o.Status,
            User = o.User != null ? UserMapper.MapTo(o.User) : null,
            ShippingMethod = o.ShippingMethod != null ? MapTo(o.ShippingMethod) : null,
            OrderAddress = o.OrderAddress != null ? UserMapper.MapTo(o.OrderAddress) : null,
            OrderItems = o.OrderItems?.Select(i => MapTo(i)).ToList() ?? []
        };
    }

    // OrderItem
    public static OrderItemDto MapTo(OrderItem i)
    {
        return new OrderItemDto()
        {
            Id = i.Id,
            Product = i.Product != null ? ProductMapper.MapTo(i.Product) : null,
            Price = i.Price,
            Quantity = i.Quantity
        };
    }

    public static OrderItem MapTo(UpdateOrderItemDto dto, Guid oid, Money price)
    {
        return new OrderItem()
        {
            ProductId = dto.ProductId,
            Quantity = dto.Quantity,
            Price = price,
            OrderId = oid
        };
    }

    public static OrderItem MapTo(OrderItem item, UpdateOrderItemDto dto)
    {
        item.ProductId = dto.ProductId;
        item.Quantity = dto.Quantity;
        return item;
    }

    // ShippingMethod
    public static ShippingMethodDto MapTo(ShippingMethod s)
    {
        return new ShippingMethodDto()
        {
            Id = s.Id,
            Name = s.Name,
            Price = s.Price
        };
    }
}


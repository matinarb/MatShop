using System;
using MatShop.Application.Utilities;
using MatShop.Domain.OrderAgg;
using MatShop.Domain.Repository;
using MatShop.Domain.Shared.ValueObject;
using MatShop.Domain.Shared;
using MatShop.Application.DTO.Orders;
using MatShop.Application.Mappers;

namespace MatShop.Application.Services.Orders;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    public OrderService(IOrderRepository orderRepository, IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
    }
    public async Task<OperationResult> UpdateOrderItem(Guid uid, UpdateOrderItemDto dto)
    {
        var order = await _orderRepository.GetPendingOrder(uid);
        var product = await _productRepository.GetProductById(dto.ProductId);
        if (product == null)
            return OperationResult.NotFound("محصول یافت نشد");

        if (dto.Quantity <= 0)
            return await RemoveOrderItem(uid, dto.ProductId);

        var price = Money.FromRial(dto.Quantity * product.Price.RialValue);

        // order doesnt exist Condition
        if (order == null)
        {
            order = await _orderRepository.Add(new Order()
            {
                UserId = uid
            });
            await _orderRepository.AddOrderItem(OrderMapper.MapTo(dto, order.Id, price));

            await _orderRepository.Save();
            return OperationResult.Success();
        }

        // update order item Condition
        foreach (var item in order.OrderItems)
        {
            if (item.ProductId == product.Id)
            {
                item.Quantity = dto.Quantity;
                item.Price = price;
                await _orderRepository.UpdateOrderItem(item);
                await _orderRepository.Save();
                return OperationResult.Success();
            }
        }

        // Add order item Condition
        await _orderRepository.AddOrderItem(OrderMapper.MapTo(dto, order.Id, price));
        await _orderRepository.Save();
        return OperationResult.Success();
    }


    public async Task<OperationResult> RemoveOrderItem(Guid uid, Guid pid)
    {
        var order = await _orderRepository.GetPendingOrder(uid);
        if (order == null)
            return OperationResult.NotFound("سفارش یافت نشد");
        var orderItem = order.OrderItems.FirstOrDefault(o => o.ProductId == pid);
        if (orderItem == null)
            return OperationResult.NotFound("آیتم یافت نشد");

        await _orderRepository.RemoveOrderItem(orderItem.Id);
        await _orderRepository.Save();
        return OperationResult.Success();
    }


    public async Task<OperationResult> Checkout(Guid uid, CheckoutOrderDto dto)
    {
        var order = await _orderRepository.GetPendingOrder(uid);
        if (order is null || order.OrderItems.Count == 0)
            return OperationResult.Error("سفارش یافت نشد");

        // Checking for Quentity
        foreach (var item in order.OrderItems)
        {
            var product = await _productRepository.GetProductById(item.ProductId);
            if (product is null)
                return OperationResult.Error($"محصول {item.ProductId} یافت نشد");

            if (product.Quantity < item.Quantity)
                return OperationResult.Error($"موجودی محصول '{product.Title}' کافی نیست. موجودی: {product.Quantity}, درخواست: {item.Quantity}");
        }

        // Decreasing Quantity
        foreach (var item in order.OrderItems)
        {
            var product = await _productRepository.GetProductById(item.ProductId);
            product!.Quantity -= item.Quantity;  // کسر موجودی
            await _productRepository.Update(product);
        }

        order.OrderAddressId = dto.AddressId;
        order.ShippingMethodId = dto.ShippingMethodId;
        order.Status = OrderStatusType.Checkout;
        order.TotalPrice = Money.FromRial(order.OrderItems.Sum(i => i.Price.RialValue));


        await _orderRepository.Update(order);
        await _orderRepository.Save();

        return OperationResult.Success();
    }

    public async Task<OperationResult> CancelOrder(Guid uid, Guid id)
    {
        var order = await _orderRepository.GetOrderById(id);
        if (order == null || order.UserId != uid)
            return OperationResult.NotFound("سفارش یافت نشد");

        if (order.Status == OrderStatusType.Finally)
            return OperationResult.Error("سفارش انجام شده است");

        order.Status = OrderStatusType.Cancelled;
        await _orderRepository.Update(order);
        await _orderRepository.Save();

        return OperationResult.Success();
    }

    public async Task<OperationResult<BasePagination<OrderDto>>> GetOrdersByFilter(OrderPaginationParam p)
    {
        var pagedOrders = new BasePagination<OrderDto>();
        var count = await _orderRepository.GetOrdersCount(p.UserId, p.StatusType);
        pagedOrders.GeneratePaging(count, p.Take, p.PageId);
        var orders = await _orderRepository.GetOrders(pagedOrders.Skip, pagedOrders.Take, p.UserId, p.StatusType);
        pagedOrders.Data = orders.Select(o => OrderMapper.MapTo(o)).ToList();

        return OperationResult<BasePagination<OrderDto>>.Success(pagedOrders);
    }

    public async Task<OperationResult<OrderDto>> GetOrderById(Guid uid, Guid id)
    {
        var order = await _orderRepository.GetOrderById(id);
        if (order == null || order.UserId != uid)
            return OperationResult<OrderDto>.NotFound("سفارش یافت نشد");

        return OperationResult<OrderDto>.Success(OrderMapper.MapTo(order));
    }

    public async Task<OperationResult<OrderDto>> GetPendingOrder(Guid userId)
    {
        var order = await _orderRepository.GetPendingOrder(userId);
        if (order == null)
            return OperationResult<OrderDto>.NotFound("سفارش یافت نشد");

        return OperationResult<OrderDto>.Success(OrderMapper.MapTo(order));
    }


}

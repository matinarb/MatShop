using Endpiont.api.Common;
using MatShop.Application.DTO.Orders;
using MatShop.Application.Services.Orders;
using MatShop.Application.Utilities;
using MatShop.Domain.OrderAgg;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Endpiont.api.Controllers;

[Route("api/[controller]")]
public class OrdersController : BaseController
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<OperationResult<BasePagination<OrderDto>>>> GetOrdersByFilter(
        [FromQuery] OrderStatusType statusType,
        [FromQuery] int pageId = 1
        )
    {
        var userId = User.GetUserId();
        var orders = await _orderService.GetOrdersByFilter(new OrderPaginationParam
        {
            PageId = pageId,
            StatusType = statusType,
            Take = 10,
            UserId = userId
        });

        return ToActionResult(orders);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("/api/admin/Orders")]
    public async Task<ActionResult<OperationResult<BasePagination<OrderDto>>>> GetOrdersByFilterAdmin(
        [FromQuery] OrderStatusType statusType,
        [FromQuery] Guid? uid = null,
        [FromQuery] int pageId = 1)
    {
        var orders = await _orderService.GetOrdersByFilter(new OrderPaginationParam
        {
            PageId = pageId,
            StatusType = statusType,
            Take = 10,
            UserId = uid
        });

        return ToActionResult(orders);
    }

    [Authorize]
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OperationResult<OrderDto>>> GetOrderById(Guid id)
    {
        var order = await _orderService.GetOrderById(User.GetUserId(), id);

        return ToActionResult(order);
    }

    [Authorize]
    [HttpGet("pending")]
    public async Task<ActionResult<OperationResult<OrderDto>>> GetPendingOrder()
    {
        var userId = User.GetUserId();
        var order = await _orderService.GetPendingOrder(userId);

        return ToActionResult(order);
    }

    [Authorize]
    [HttpPost("items")]
    public async Task<ActionResult<OperationResult>> UpdateOrderItem([FromBody] UpdateOrderItemDto dto)
    {
        var userId = User.GetUserId();
        var result = await _orderService.UpdateOrderItem(userId, dto);

        return ToActionResult(result);
    }

    [Authorize]
    [HttpDelete("items/{productId:guid}")]
    public async Task<ActionResult<OperationResult>> RemoveOrderItem(Guid productId)
    {
        var userId = User.GetUserId();
        var result = await _orderService.RemoveOrderItem(userId, productId);

        return ToActionResult(result);
    }

    [Authorize(Policy = "UserVerified")]
    [HttpPut("checkout")]
    public async Task<ActionResult<OperationResult>> Checkout([FromBody] CheckoutOrderDto dto)
    {
        var result = await _orderService.Checkout(User.GetUserId(), dto);

        return ToActionResult(result);
    }

    [Authorize]
    [HttpPut("cancel/{id:guid}")]
    public async Task<ActionResult<OperationResult>> CancelOrder(Guid id)
    {
        var result = await _orderService.CancelOrder(User.GetUserId(), id);

        return ToActionResult(result);
    }


}

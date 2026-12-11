using E_Commerce.Application.DTOs;
using E_Commerce.Application.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> CreateOrder(CreateOrderDto createOrderDto)
    {
        var order = await _orderService.CreateOrderAsync(createOrderDto);
        return order is null ? BadRequest("Failed to create order.") : Ok(order);
    }

    [HttpGet]
    [OutputCache]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetOrders()
    {
        var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
            ?? string.Empty;
        var orders = await _orderService.GetOrdersForUserAsync(email);
        return Ok(orders);
    }

    [HttpGet("{id}")]
    [OutputCache]
    public async Task<ActionResult<OrderDto>> GetOrder(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpGet("deliveryMethods")]
    [OutputCache]
    public async Task<ActionResult<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethods()
    {
        var methods = await _orderService.GetDeliveryMethodsAsync();
        return Ok(methods);
    }
}
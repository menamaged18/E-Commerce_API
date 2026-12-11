using E_Commerce.Application.DTOs;

namespace E_Commerce.Application.Orders;

public interface IOrderService
{
    Task<OrderDto?> CreateOrderAsync(CreateOrderDto createOrderDto);

    Task<IReadOnlyList<OrderDto>> GetOrdersForUserAsync(string buyerEmail);

    Task<OrderDto?> GetOrderByIdAsync(int id);

    Task<IReadOnlyList<DeliveryMethodDto>> GetDeliveryMethodsAsync();
}
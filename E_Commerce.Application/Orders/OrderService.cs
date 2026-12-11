using AutoMapper;
using E_Commerce.Application.Basket;
using E_Commerce.Application.DTOs;
using E_Commerce.Domain.Common;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Domain.Orders;
using E_Commerce.Domain.Products;

namespace E_Commerce.Application.Orders;

public class OrderService : IOrderService
{
    private readonly IBasketRepository _basketRepository;
    private readonly IGenericRepository<Product> _productRepository;
    private readonly IGenericRepository<DeliveryMethod> _deliveryMethodRepository;
    private readonly IGenericRepository<Order> _orderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrderService(
        IBasketRepository basketRepository,
        IGenericRepository<Product> productRepository,
        IGenericRepository<DeliveryMethod> deliveryMethodRepository,
        IGenericRepository<Order> orderRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _basketRepository = basketRepository;
        _productRepository = productRepository;
        _deliveryMethodRepository = deliveryMethodRepository;
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<OrderDto?> CreateOrderAsync(CreateOrderDto createOrderDto)
    {
        // Fetch basket from Redis
        var basket = await _basketRepository.GetBasketAsync(createOrderDto.BasketId);
        if (basket is null || !basket.Items.Any())
        {
            return null;
        }

        // Validate product prices against DB
        foreach (var item in basket.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.Id);
            if (product is null)
            {
                return null;
            }

            if (product.Price != item.Price)
            {
                return null;
            }
        }

        // Get delivery method
        var deliveryMethod = await _deliveryMethodRepository.GetByIdAsync(createOrderDto.DeliveryMethodId);
        if (deliveryMethod is null)
        {
            return null;
        }

        // Map basket items to order items
        var orderItems = basket.Items.Select(item => new OrderItem
        {
            ProductId = item.Id,
            ProductName = item.Name,
            PictureUrl = item.PictureUrl,
            Price = item.Price,
            Quantity = item.Quantity,
            ItemOrdered = new ProductItemOrdered
            {
                ProductId = item.Id,
                ProductName = item.Name,
                PictureUrl = item.PictureUrl
            }
        }).ToList();

        // Calculate subtotal
        var subTotal = orderItems.Sum(i => i.Price * i.Quantity);

        // Calculate total with delivery method cost
        var total = subTotal + deliveryMethod.Price;

        // Create order
        var order = new Order
        {
            UserEmail = createOrderDto.BuyerEmail,
            OrderDate = DateTimeOffset.UtcNow,
            Status = OrderStatus.Pending,
            ShippingAddress = new OrderAddress
            {
                FirstName = createOrderDto.ShippingAddress.FirstName,
                LastName = createOrderDto.ShippingAddress.LastName,
                Street = createOrderDto.ShippingAddress.Street,
                City = createOrderDto.ShippingAddress.City,
                Country = createOrderDto.ShippingAddress.Country
            },
            DeliveryMethod = deliveryMethod,
            Items = orderItems,
            SubTotal = subTotal,
            Total = total
        };

        _orderRepository.Add(order);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<OrderDto>(order);
    }

    public async Task<IReadOnlyList<OrderDto>> GetOrdersForUserAsync(string buyerEmail)
    {
        // For now, return all orders filtered by buyer email in memory
        // Specification pattern will handle filtering properly later
        var allOrders = await _orderRepository.GetAllAsync();
        var userOrders = allOrders.Where(o => o.UserEmail == buyerEmail).ToList();
        return _mapper.Map<IReadOnlyList<OrderDto>>(userOrders);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        return order is null ? null : _mapper.Map<OrderDto>(order);
    }

    public async Task<IReadOnlyList<DeliveryMethodDto>> GetDeliveryMethodsAsync()
    {
        var deliveryMethods = await _deliveryMethodRepository.GetAllAsync();
        return _mapper.Map<IReadOnlyList<DeliveryMethodDto>>(deliveryMethods);
    }
}
using E_Commerce.Domain.Common;

namespace E_Commerce.Domain.Orders;

public class Order : BaseEntity
{
    public string UserEmail { get; set; } = string.Empty;

    public DateTimeOffset OrderDate { get; set; }

    public OrderStatus Status { get; set; }

    public OrderAddress ShippingAddress { get; set; } = new();

    public DeliveryMethod DeliveryMethod { get; set; } = null!;

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

    public decimal SubTotal { get; set; }

    public decimal Total { get; set; }
}

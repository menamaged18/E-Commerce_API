using E_Commerce.Domain.Common;

namespace E_Commerce.Domain.Orders;

public class OrderItem : BaseEntity
{
    public ProductItemOrdered ItemOrdered { get; set; } = new();

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string PictureUrl { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Quantity { get; set; }
}

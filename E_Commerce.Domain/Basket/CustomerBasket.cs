namespace E_Commerce.Domain.Basket;

public class CustomerBasket
{
    public string Id { get; set; } = string.Empty;

    public ICollection<BasketItem> Items { get; set; } = new List<BasketItem>();
}

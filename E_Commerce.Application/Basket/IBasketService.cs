using E_Commerce.Domain.Basket;

namespace E_Commerce.Application.Basket;

public interface IBasketService
{
    Task<CustomerBasket?> GetBasketAsync(string basketId);

    Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? ttl = null);

    Task<bool> DeleteBasketAsync(string basketId);
}
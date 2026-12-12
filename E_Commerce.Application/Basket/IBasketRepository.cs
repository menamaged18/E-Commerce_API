using E_Commerce.Domain.Basket;

namespace E_Commerce.Application.Basket;

public interface IBasketRepository
{
    Task<CustomerBasket?> GetBasketAsync(string basketId);
    Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? TTL = default);
    Task<bool> DeleteBasketAsync(string basketId);
}

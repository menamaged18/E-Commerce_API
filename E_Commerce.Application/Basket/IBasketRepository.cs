using E_Commerce.Domain.Basket;

namespace E_Commerce.Application.Basket;

public interface IBasketRepository
{
    Task<CustomerBasket?> GetBasketAsync(string basketId);

    Task<CustomerBasket?> UpdateBasketAsync(CustomerBasket basket);

    Task<bool> DeleteBasketAsync(string basketId);
}
using E_Commerce.Domain.Basket;

namespace E_Commerce.Application.Basket;

public class BasketService : IBasketService
{
    private readonly IBasketRepository _basketRepository;

    public BasketService(IBasketRepository basketRepository)
    {
        _basketRepository = basketRepository;
    }

    public async Task<CustomerBasket?> GetBasketAsync(string basketId)
    {
        if (string.IsNullOrWhiteSpace(basketId))
        {
            return null;
        }

        return await _basketRepository.GetBasketAsync(basketId);
    }

    public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? ttl = null)
    {
        if (basket is null || string.IsNullOrWhiteSpace(basket.Id))
        {
            return null;
        }

        return await _basketRepository.CreateOrUpdateBasketAsync(basket, ttl);
    }

    public async Task<bool> DeleteBasketAsync(string basketId)
    {
        if (string.IsNullOrWhiteSpace(basketId))
        {
            return false;
        }

        return await _basketRepository.DeleteBasketAsync(basketId);
    }
}
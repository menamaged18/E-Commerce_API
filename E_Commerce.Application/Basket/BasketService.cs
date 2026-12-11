using E_Commerce.Application.Basket;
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
        return await _basketRepository.GetBasketAsync(basketId);
    }

    public async Task<CustomerBasket?> UpdateBasketAsync(CustomerBasket basket)
    {
        if (basket is null || string.IsNullOrEmpty(basket.Id))
        {
            return null;
        }

        return await _basketRepository.UpdateBasketAsync(basket);
    }

    public async Task<bool> DeleteBasketAsync(string basketId)
    {
        return await _basketRepository.DeleteBasketAsync(basketId);
    }
}
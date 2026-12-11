using E_Commerce.Application.Basket;
using E_Commerce.Domain.Basket;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BasketsController : ControllerBase
{
    private readonly IBasketService _basketService;

    public BasketsController(IBasketService basketService)
    {
        _basketService = basketService;
    }

    [HttpGet]
    [OutputCache]
    public async Task<ActionResult<CustomerBasket>> GetBasket([FromQuery] string id)
    {
        var basket = await _basketService.GetBasketAsync(id);
        return basket is null ? NotFound() : Ok(basket);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerBasket>> UpdateBasket(CustomerBasket basket)
    {
        var updatedBasket = await _basketService.UpdateBasketAsync(basket);
        return updatedBasket is null ? BadRequest() : Ok(updatedBasket);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteBasket(string id)
    {
        var deleted = await _basketService.DeleteBasketAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
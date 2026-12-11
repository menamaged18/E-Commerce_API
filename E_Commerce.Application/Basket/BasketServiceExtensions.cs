using E_Commerce.Application.Basket;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.Application.Basket;

public static class BasketServiceExtensions
{
    public static IServiceCollection AddBasketServices(this IServiceCollection services)
    {
        services.AddScoped<IBasketService, BasketService>();
        return services;
    }
}
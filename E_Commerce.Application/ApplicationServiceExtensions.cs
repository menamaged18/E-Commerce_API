using AutoMapper;
using E_Commerce.Application.MappingProfiles;
using E_Commerce.Application.Orders;
using E_Commerce.Application.Products;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.Application;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var mappingConfig = new MapperConfiguration(mc =>
        {
            mc.AddProfile(new ProductMappingProfile());
        });
        IMapper mapper = mappingConfig.CreateMapper();
        services.AddSingleton(mapper);
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();
        return services;
    }
}
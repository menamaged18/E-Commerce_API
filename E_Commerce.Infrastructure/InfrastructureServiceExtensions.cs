using E_Commerce.Application.Basket;
using E_Commerce.Application.Payments;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using E_Commerce.Infrastructure.Payments;
using E_Commerce.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.Infrastructure;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddSingleton<IBasketRepository, BasketRepository>();
        services.AddScoped<IPaymentService, PaymentService>();

        return services;
    }
}

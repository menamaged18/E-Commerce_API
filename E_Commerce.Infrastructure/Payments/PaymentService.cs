using E_Commerce.Application.Basket;
using E_Commerce.Application.Payments;
using E_Commerce.Infrastructure.Identity;
using Microsoft.Extensions.Configuration;
using Stripe;

namespace E_Commerce.Infrastructure.Payments;

public class PaymentService : IPaymentService
{
    private readonly IBasketRepository _basketRepository;
    private readonly AppDbContext _context;

    public PaymentService(
        IBasketRepository basketRepository,
        AppDbContext context,
        IConfiguration configuration)
    {
        _basketRepository = basketRepository;
        _context = context;
        StripeConfiguration.ApiKey = configuration["Stripe:SecretKey"]
            ?? throw new InvalidOperationException("Stripe:SecretKey is not configured.");
    }

    public async Task<string?> CreateOrUpdatePaymentIntent(string basketId)
    {
        var basket = await _basketRepository.GetBasketAsync(basketId);
        if (basket is null || !basket.Items.Any())
        {
            return null;
        }

        var amount = (long)(basket.Items.Sum(i => i.Price * i.Quantity) * 100); // Convert to cents

        var options = new PaymentIntentCreateOptions
        {
            Amount = amount,
            Currency = "usd",
            AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
            {
                Enabled = true
            },
            Metadata = new Dictionary<string, string>
            {
                { "basketId", basketId }
            }
        };

        var service = new PaymentIntentService();
        var intent = await service.CreateAsync(options);

        return intent.ClientSecret;
    }
}
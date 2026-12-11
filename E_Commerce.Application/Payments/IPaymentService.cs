namespace E_Commerce.Application.Payments;

public interface IPaymentService
{
    Task<string?> CreateOrUpdatePaymentIntent(string basketId);
}
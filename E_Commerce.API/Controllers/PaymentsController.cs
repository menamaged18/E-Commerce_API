using E_Commerce.Application.Payments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost("{basketId}")]
    public async Task<ActionResult<string>> CreateOrUpdatePaymentIntent(string basketId)
    {
        var clientSecret = await _paymentService.CreateOrUpdatePaymentIntent(basketId);
        return clientSecret is null ? BadRequest("Basket is empty or not found.") : Ok(clientSecret);
    }
}
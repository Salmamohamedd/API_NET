using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contracts;
using Shared.DTOs.BasketModule;

namespace Presentation.Controllers
{
    public class PaymentsController(IServiceManager _serviceManager) : ApiController
    {
        [HttpPost("{basketId}")]
        public async Task<ActionResult<BasketDto>> CreateOrUpdatePaymentIntent(string basketId)
            => Ok(await _serviceManager.PaymentService.CreateOrUpdatePaymentIntentAsync(basketId));

        [HttpPost("webhook")]
        public async Task<IActionResult> Index()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var signatureHeader = Request.Headers["Stripe-Signature"];

            await _serviceManager.PaymentService.UpdatePaymentStatusAsync(json, signatureHeader);
            return new EmptyResult();

            
        }
    }
}

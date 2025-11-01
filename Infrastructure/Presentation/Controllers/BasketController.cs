using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contracts;
using Shared.DTOs.BasketModule;

namespace Presentation.Controllers
{
    [Authorize]
    public class BasketController(IServiceManager _serviceManager) : ApiController
    {
        // Get
        [HttpGet] // BaseUrl/api/Basket?id=Basket01 [GET]
        public async Task<ActionResult<BasketDto>> GetBasketAsync(string id)
            => Ok(await _serviceManager.BasketService.GetBasketAsync(id));
        // Post
        [HttpPost] // BaseUrl/api/Basket [POST]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basketDto)
            => Ok(await _serviceManager.BasketService.CreateOrUpdateBasketAsync(basketDto));
        // Delete
        [HttpDelete("{id}")] // BaseUrl/api/Basket/Basket01 [DELETE]
        public async Task<ActionResult> DeleteBasketAsync(string id)
        {
            await _serviceManager.BasketService.DeleteBasketAsync(id);
            return NoContent(); // 204
        }
    }
}

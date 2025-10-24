using Domain.Entities.BasketModule;

namespace Domain.Contracts
{
    public interface IBasketRepository
    {
        // Get basket by Id
        Task<CustomerBasket?> GetBasketAsync(string id);
        // Create or update basket
        Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeToLive = null);
        // Delete basket by Id
        Task<bool> DeleteBasketAsync(string id);
    }
}

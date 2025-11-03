using Shared.DTOs.BasketModule;

namespace Services.Abstraction.Contracts
{
    public interface IPaymentService
    {
        Task<BasketDto> CreateOrUpdatePaymentIntentAsync(string basketId);
    }
}

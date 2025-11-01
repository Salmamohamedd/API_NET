using Shared.DTOs.OrderModule;

namespace Services.Abstraction.Contracts
{
    public interface IOrderService
    {
        // GetOrderById => takes a Guid id and returns an OrderResult
        Task<OrderResult> GetOrderByIdAsync(Guid id);
        // GetAllBy Email => takes a string email and returns a list of OrderResult
        Task<IEnumerable<OrderResult>> GetOrdersByEmailAsync(string userEmail);
        // CreateOrder => takes an OrderRequest & string email and returns an OrderResult
        Task<OrderResult> CreateOrderAsync(OrderRequest order, string userEmail);
        // GetDeliveryMethods => returns IEnumerable<DeliveryMethodResult>
        Task<IEnumerable<DeliveryMethodResult>> GetDeliveryMethodsAsync();
    }
}

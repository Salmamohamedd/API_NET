using AutoMapper;
using Domain.Contracts;
using Domain.Entities.BasketModule;
using Domain.Entities.OrderModule;
using Domain.Entities.ProductModule;
using Domain.Exceptions;
using Services.Abstraction.Contracts;
using Shared.DTOs.OrderModule;

namespace Services.Implementations
{
    public class OrderService(IMapper _mapper,
        IBasketRepository _basketRepository, IUnitOfWork _unitOfWork) : IOrderService
    {
        public async Task<OrderResult> CreateOrderAsync(OrderRequest order, string userEmail)
        {
            // 1] Map AddressDto to Address Entity
            var address = _mapper.Map<Address>(order.ShippingAddress);
            // 2] GetOrderItems ==> BasketId ==> Basket ==> BasketItems [Id]
            var basket = await _basketRepository.GetBasketAsync(order.BasketId)
                ?? throw new BasketNotFoundException(order.BasketId);
            var orderItems = new List<OrderItem>();
            foreach (var item in basket.BasketItems)
            {
                var product = await _unitOfWork.GetRepository<Product, int>()
                    .GetByIdAsync(item.Id) ?? throw new ProductNotFoundException(item.Id);
                orderItems.Add(CreateOrderItem(item, product));
            }
            // 3] GetDeliveryMethod ==> DeliveryMethodId ==> DB
            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>()
                .GetByIdAsync(order.DeliveryMethodId) 
                ?? throw new DeliveryMethodNotFoundException(order.DeliveryMethodId);
            // 4] Calculate Subtotal ==> OrderItems ==> OrderItem.Quantity * OrderItem.Price
            var subTotal = orderItems.Sum(o => o.Price * o.Quantity);
            // 5] Create object from order ==> params, Add DB, Save Changes
            var orderToCreate = new Order(userEmail, address, orderItems, deliveryMethod, subTotal);
            await _unitOfWork.GetRepository<Order, Guid>().AddAsync(orderToCreate); // saved locally
            await _unitOfWork.SaveChangesAsync(); // saved in DB
            // 6] Map<Order, OrderResult> 
            return _mapper.Map<OrderResult>(orderToCreate);
        }

        private OrderItem CreateOrderItem(BasketItem item, Product product)
        {
            var productInOrder = new ProductInOrderItem(product.Id, product.Name, product.PictureUrl);
            return new OrderItem(productInOrder, item.Price, item.Quantity);
        }

        public Task<IEnumerable<DeliveryMethodResult>> GetDeliveryMethodsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<OrderResult> GetOrderByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<OrderResult>> GetOrdersByEmailAsync(string userEmail)
        {
            throw new NotImplementedException();
        }
    }
}

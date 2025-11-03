using AutoMapper;
using Domain.Contracts;
using Domain.Entities.BasketModule;
using Domain.Entities.OrderModule;
using Domain.Entities.ProductModule;
using Domain.Exceptions;
using Domain.Exceptions.NotFoundExceptions;
using Services.Abstraction.Contracts;
using Services.Specifications;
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
            var orderRepo = _unitOfWork.GetRepository<Order, Guid>();
            // 3] GetDeliveryMethod ==> DeliveryMethodId ==> DB
            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>()
                .GetByIdAsync(order.DeliveryMethodId) 
                ?? throw new DeliveryMethodNotFoundException(order.DeliveryMethodId);
            var orderExists = await orderRepo.GetByIdAsync(new OrderWithPaymentIntentIdSpecifications(basket.PaymentIntentId));
            if(orderExists != null)
            {
                orderRepo.Delete(orderExists);
                // order items => order 
                await _unitOfWork.SaveChangesAsync();
            }
            // 4] Calculate Subtotal ==> OrderItems ==> OrderItem.Quantity * OrderItem.Price
            var subTotal = orderItems.Sum(o => o.Price * o.Quantity);
            // 5] Create object from order ==> params, Add DB, Save Changes
            var orderToCreate = new Order(userEmail, address, orderItems, deliveryMethod, subTotal, basket.PaymentIntentId);
            await orderRepo.AddAsync(orderToCreate); // saved locally
            await _unitOfWork.SaveChangesAsync(); // saved in DB
            // 6] Map<Order, OrderResult> 
            return _mapper.Map<OrderResult>(orderToCreate);
        }

        private OrderItem CreateOrderItem(BasketItem item, Product product)
        {
            var productInOrder = new ProductInOrderItem(product.Id, product.Name, product.PictureUrl);
            return new OrderItem(productInOrder, product.Price, item.Quantity);
        }

        public async Task<IEnumerable<DeliveryMethodResult>> GetDeliveryMethodsAsync()
        {
            var deliveryMethods = await _unitOfWork.GetRepository<DeliveryMethod, int>()
                .GetAllAsync();
            return _mapper.Map<IEnumerable<DeliveryMethodResult>>(deliveryMethods);
        }

        public async Task<OrderResult> GetOrderByIdAsync(Guid id)
        {
            var order = await _unitOfWork.GetRepository<Order, Guid>()
                .GetByIdAsync(new OrderWithIncludesSpecifications(id))
                ?? throw new OrderNotFoundException(id);
            return _mapper.Map<OrderResult>(order);
        }

        public async Task<IEnumerable<OrderResult>> GetOrdersByEmailAsync(string userEmail)
        {
            var orders = await _unitOfWork.GetRepository<Order, Guid>()
                .GetAllAsync(new OrderWithIncludesSpecifications(userEmail));
            return _mapper.Map<IEnumerable<OrderResult>>(orders);
        }
    }
}

using AutoMapper;
using Domain.Contracts;
using Domain.Entities.OrderModule;
using Domain.Exceptions.NotFoundExceptions;
using Microsoft.Extensions.Configuration;
using Services.Abstraction.Contracts;
using Shared.DTOs.BasketModule;
using Stripe;
using Product = Domain.Entities.ProductModule.Product;
namespace Services.Implementations
{
    public class PaymentService(IConfiguration _configuration, IBasketRepository _basketRepository,
        IUnitOfWork _unitOfWork, IMapper _mapper) : IPaymentService
    {
        public async Task<BasketDto> CreateOrUpdatePaymentIntentAsync(string basketId)
        {
            // 0] Install stripe.net
            // 1] set up key [secret key] => stripe key
            StripeConfiguration.ApiKey = _configuration.GetSection("StripeSettings")["SecretKey"];
            // 2] Get basket [by basketId]
            var basket = await _basketRepository.GetBasketAsync(basketId)
                ?? throw new BasketNotFoundException(basketId);
            // 3] Validate items price => [basket.item.price = product.price] => product from db
            foreach(var item in basket.BasketItems)
            {
                var product = await _unitOfWork.GetRepository<Product, int>()
                    .GetByIdAsync(item.Id)
                    ?? throw new ProductNotFoundException(item.Id);
                item.Price = product.Price;
            }
            // 4] validate shipping price => get deliveryMethod [DeliveryMethodId] => shippingPrice = deliveryMethod.Price
            if (!basket.DeliveryMethodId.HasValue) throw new Exception("No delivery method selected");
            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>()
                .GetByIdAsync(basket.DeliveryMethodId.Value)
                ?? throw new DeliveryMethodNotFoundException(basket.DeliveryMethodId.Value);
            basket.ShippingPrice = deliveryMethod.Price;
            // 5] total => [Subtotal + shippingPrice] => cent => * 100 => long
            //          => [basket.tems.q * basket.items.price] + shippingPrice [DeliveryMethod.Price]
            var amount = (long) (basket.BasketItems.Sum(i => i.Quantity * i.Price) + basket.ShippingPrice) * 100;
            // 6] create or update paymentIntentId
            var stripeService = new PaymentIntentService();
            if (string.IsNullOrEmpty(basket.PaymentIntentId))
            {
                // create
                var options = new PaymentIntentCreateOptions
                {
                    Amount = amount,
                    Currency = "USD",
                    PaymentMethodTypes = ["card"]
                };
                var paymentIntent = await stripeService.CreateAsync(options);
                basket.PaymentIntentId = paymentIntent.Id;
                basket.ClientSecret = paymentIntent.ClientSecret;
            }
            else
            {
                // update
                var options = new PaymentIntentUpdateOptions
                {
                    Amount = amount
                };
                await stripeService.UpdateAsync(basket.PaymentIntentId, options);
            }
            // 7] save changes [update] basket
            await _basketRepository.CreateOrUpdateBasketAsync(basket);
            // 8] map to BasketDto and return
            return _mapper.Map<BasketDto>(basket);
        }
    }
}

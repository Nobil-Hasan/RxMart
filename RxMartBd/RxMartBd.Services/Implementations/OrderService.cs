using System;
using System.Linq;
using System.Threading.Tasks;
using RxMartBd.Core.Entities;
using RxMartBd.Data.Context;
using RxMartBd.Services.DTOs;
using RxMartBd.Services.Interfaces;

namespace RxMartBd.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly RxMartDbContext _context;

        public OrderService(RxMartDbContext context)
        {
            _context = context;
        }

        public async Task<Order> CreateOrderAsync(CheckoutRequestDto checkoutData)
        {
            // 1. Create and save the Shipping Address using the EXACT Bangladesh-localized fields
            var shippingAddress = new Address
            {
                UserId = checkoutData.UserId,
                AddressType = checkoutData.ShippingDetails.AddressType,
                Division = checkoutData.ShippingDetails.Division,
                District = checkoutData.ShippingDetails.District,
                Thana = checkoutData.ShippingDetails.Thana,
                DetailedAddress = checkoutData.ShippingDetails.DetailedAddress,
                PhoneNumber = checkoutData.ShippingDetails.PhoneNumber,
                IsDefault = true
            };

            _context.Set<Address>().Add(shippingAddress);
            await _context.SaveChangesAsync(); // Saves to DB and populates shippingAddress.Id

            // 2. Generate a unique Order Number
            string orderNumber = $"RX-{DateTime.UtcNow.Year}-{new Random().Next(10000, 99999)}";

            // 3. Map the Order Entity
            var order = new Order
            {
                OrderNumber = orderNumber,
                UserId = checkoutData.UserId,
                ShippingAddressId = shippingAddress.Id,
                PromotionId = checkoutData.PromotionId,
                SubTotal = checkoutData.SubTotal,
                DeliveryCharge = checkoutData.DeliveryCharge,
                DiscountAmount = checkoutData.DiscountAmount,
                TotalAmount = checkoutData.TotalAmount,
                PaymentMethod = checkoutData.PaymentMethod,
                OrderStatus = "Pending",
                OrderDate = DateTime.UtcNow
            };

            // 4. Map the Order Items
            foreach (var item in checkoutData.Items)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductVariantId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price
                });
            }

            // 5. Save the final Order with all items
            _context.Set<Order>().Add(order);
            await _context.SaveChangesAsync();

            return order;
        }
    }
}
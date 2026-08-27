using System.Collections.Generic;

namespace RxMartBd.Services.DTOs
{
    public class CheckoutRequestDto
    {
        public int UserId { get; set; }
        public ShippingAddressDto ShippingDetails { get; set; } = new ShippingAddressDto();
        public string PaymentMethod { get; set; } = string.Empty;
        public int? PromotionId { get; set; }

        public decimal SubTotal { get; set; }
        public decimal DeliveryCharge { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }

        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }

    // --- FIXED: Now perfectly matches the Address.cs entity properties! ---
    public class ShippingAddressDto
    {
        public string AddressType { get; set; } = "Home";
        public string Division { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Thana { get; set; } = string.Empty;
        public string DetailedAddress { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
    }

    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
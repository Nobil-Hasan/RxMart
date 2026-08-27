using System;
using System.Collections.Generic;
using System.Text;

namespace RxMartBd.Core.Entities
{
    public class Order : BaseEntity
    {
        public string OrderNumber { get; set; } = string.Empty; // e.g., "RX-2026-0001"
        public int UserId { get; set; }
        public int ShippingAddressId { get; set; }
        public int? PromotionId { get; set; } // Nullable because not everyone uses a coupon

        // Financials
        public decimal SubTotal { get; set; }
        public decimal DeliveryCharge { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }

        public string OrderStatus { get; set; } = "Pending"; // Pending, Processing, Shipped, Delivered, Canceled
        public string PaymentMethod { get; set; } = "COD"; // COD, bKash, SSLCommerz
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public User User { get; set; } = null!;
        public Address ShippingAddress { get; set; } = null!;
        public Payment? Payment { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public Promotion? Promotion { get; set; } 
    }
}

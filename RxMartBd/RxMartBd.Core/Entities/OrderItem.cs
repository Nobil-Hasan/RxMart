using System;
using System.Collections.Generic;
using System.Text;

namespace RxMartBd.Core.Entities
{
    public class OrderItem : BaseEntity
    {
        public int OrderId { get; set; }
        public int ProductVariantId { get; set; }
        public int Quantity { get; set; }

        // Snapshot of the price at the exact moment of purchase
        public decimal UnitPrice { get; set; }

        // Navigation Properties
        public Order Order { get; set; } = null!;
        public ProductVariant ProductVariant { get; set; } = null!;
    }
}

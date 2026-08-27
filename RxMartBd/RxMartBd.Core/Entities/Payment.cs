using System;
using System.Collections.Generic;
using System.Text;

namespace RxMartBd.Core.Entities
{
    public class Payment : BaseEntity
    {
        public int OrderId { get; set; }
        public string Provider { get; set; } = string.Empty; // bKash, Nagad, SSLCommerz
        public string? TransactionId { get; set; } // The TrxID from the payment gateway
        public decimal Amount { get; set; }
        public string PaymentStatus { get; set; } = "Pending"; // Pending, Paid, Failed, Refunded

        // Navigation Property
        public Order Order { get; set; } = null!;
    }
}

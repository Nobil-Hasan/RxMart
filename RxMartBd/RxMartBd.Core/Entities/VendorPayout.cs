using System;
using System.Collections.Generic;
using System.Text;

namespace RxMartBd.Core.Entities
{
    public class VendorPayout : BaseEntity
    {
        public int VendorId { get; set; }
        public decimal Amount { get; set; }
        public string PayoutMethod { get; set; } = "Bank Transfer"; // Bank Transfer, bKash
        public string Status { get; set; } = "Pending"; // Pending, Transferred
        public DateTime? ProcessedAt { get; set; }

        // Navigation Property
        public Vendor Vendor { get; set; } = null!;
    }
}

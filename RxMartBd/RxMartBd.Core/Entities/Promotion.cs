using System;
using System.Collections.Generic;

namespace RxMartBd.Core.Entities
{
    public class Promotion : BaseEntity
    {
        // --- EXISTING FINANCIAL/DISCOUNT FIELDS ---
        public string OfferName { get; set; } = string.Empty; // e.g., "Eid Mega Sale"
        public string CouponCode { get; set; } = string.Empty; // e.g., "EID500"
        public string DiscountType { get; set; } = "Percentage"; // Percentage, Fixed
        public decimal DiscountValue { get; set; }
        public int RequiredQty { get; set; } = 0; // Buy X...
        public int FreeQty { get; set; } = 0; // ...Get Y Free
        public bool IsActive { get; set; } = true;

        // --- NEW HERO BANNER VISUAL FIELDS ---
        public string Tagline { get; set; } = string.Empty; // e.g., "DEALS & MORE"
        public string Title { get; set; } = string.Empty; // e.g., "Next-Gen Gaming Routers Are Here."
        public string Subtitle { get; set; } = string.Empty;
        public string CtaText { get; set; } = string.Empty; // e.g., "Shop Tech"
        public string Link { get; set; } = string.Empty; // e.g., "/category/electronics"
        public string ImageUrl { get; set; } = string.Empty;
        public string BgColor { get; set; } = "#0071dc"; // Default to RxMart Blue

        // --- BENTO BOX GRID FIELD ---
        public string SizeType { get; set; } = "Small"; // Expected: "Large", "Tall", "Small"

        // Navigation Property
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
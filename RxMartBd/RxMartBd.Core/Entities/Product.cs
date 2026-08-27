using System;
using System.Collections.Generic;

namespace RxMartBd.Core.Entities
{
    public class Product : BaseEntity
    {
        public int VendorId { get; set; }
        public int CategoryId { get; set; }
        public int BrandId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? HowToUseHtml { get; set; }

        public decimal BasePrice { get; set; }
        public int StockQuantity { get; set; }
        public int LowStockThreshold { get; set; } = 10;
        public string? ThumbnailPath { get; set; }
        public bool IsApproved { get; set; } = false;

        // --- NEW: Logistics (Right Column) ---
        public bool IsFreeShipping { get; set; } = true;
        public bool IsPickupAvailable { get; set; } = true;

        // --- NEW: Ratings (Top Info) ---
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }

        // Core Relationships
        public Vendor Vendor { get; set; } = null!;
        public Category Category { get; set; } = null!;
        public Brand Brand { get; set; } = null!;

        // The Ecosystem Collections
        public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
        public ICollection<ProductAttribute> Attributes { get; set; } = new List<ProductAttribute>();
        public ICollection<ProductBenefit> Benefits { get; set; } = new List<ProductBenefit>();
        public ICollection<ProductTag> ProductTags { get; set; } = new List<ProductTag>();
        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();

        // --- FIXED: Added the Reviews collection so AutoMapper and EF Core can see them! ---
        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        // --- NEW: Walmart Layout Collections (Middle Column) ---
        public ICollection<ProductFeature> KeyFeatures { get; set; } = new List<ProductFeature>();
        public ICollection<ProductSpecification> Specifications { get; set; } = new List<ProductSpecification>();
        // --- NEW: Flash Deal Relationships ---
        public ICollection<FlashDealItem> FlashDealItems { get; set; } = new List<FlashDealItem>();
    }
}
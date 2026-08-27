using System;
using System.Collections.Generic;
using System.Text;

namespace RxMartBd.Core.Entities
{
    public class ProductVariant : BaseEntity
    {
        public int ProductId { get; set; }
        public string SizeLabel { get; set; } = string.Empty; // e.g., "50ml", "16GB RAM"
        public decimal PriceAdjustment { get; set; } = 0.00m;
        public string? SKU { get; set; }
        public int StockQuantity { get; set; }

        public Product Product { get; set; } = null!;
    }

    public class ProductAttribute : BaseEntity
    {
        public int ProductId { get; set; }
        public string AttrName { get; set; } = string.Empty; // e.g., "Screen Size"
        public string AttrValue { get; set; } = string.Empty; // e.g., "6.7 inches"

        public Product Product { get; set; } = null!;
    }

    public class ProductBenefit : BaseEntity
    {
        public int ProductId { get; set; }
        public string? IconCode { get; set; }
        public string Title { get; set; } = string.Empty; // e.g., "Fast Charging"
        public int SortOrder { get; set; }

        public Product Product { get; set; } = null!;
    }

    public class ProductImage : BaseEntity
    {
        public int ProductId { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public int SortOrder { get; set; }

        public Product Product { get; set; } = null!;
    }
}

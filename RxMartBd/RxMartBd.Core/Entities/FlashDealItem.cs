using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RxMartBd.Core.Entities
{
    public class FlashDealItem : BaseEntity
    {
        [Required]
        public int FlashDealId { get; set; }

        [Required]
        public int ProductId { get; set; }

        // The exact price during the flash deal (overrides BasePrice temporarily)
        [Required]
        [Range(0.01, 1000000)]
        public decimal SpecialPrice { get; set; }

        // Optional: Helpful for the frontend UI (e.g., "Save 30%!")
        public decimal DiscountPercentage { get; set; }

        // Optional: Limit how many items can be sold at this price
        public int AvailableQuantity { get; set; }

        // NEW: Tracks the starting stock to calculate the progress bar dynamically!
        public int InitialQuantity { get; set; }

        // Navigation Properties
        [ForeignKey("FlashDealId")]
        public FlashDeal FlashDeal { get; set; } = null!;

        [ForeignKey("ProductId")]
        public Product Product { get; set; } = null!;
    }
}
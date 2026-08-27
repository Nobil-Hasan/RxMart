using System;
using System.Collections.Generic;

namespace RxMartBd.Services.DTOs
{
    public class FlashDealDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        // The list of discounted products!
        public List<FlashDealItemDto> Items { get; set; } = new List<FlashDealItemDto>();
    }

    public class FlashDealItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductSlug { get; set; } = string.Empty;
        public string? ThumbnailPath { get; set; }

        // Crucial for the UI: Show the old price crossed out, and the new premium price
        public decimal OriginalPrice { get; set; }
        public decimal SpecialPrice { get; set; }
        public decimal DiscountPercentage { get; set; }
        public int AvailableQuantity { get; set; }

        // NEW: Tracks the starting stock to calculate the progress bar dynamically!
        public int InitialQuantity { get; set; }

        // We need these so the flash deal cards look just as good as the normal grid
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }
}
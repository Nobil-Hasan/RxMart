using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RxMartBd.Services.DTOs
{
    // Used for returning data TO the Angular frontend (Homepage Grid)
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }

        // --- NEW: Global Flash Deal Properties ---
        // If a product is on sale, these will be populated. If not, they remain null.
        public decimal? SpecialPrice { get; set; }
        public double? DiscountPercentage { get; set; }

        public int StockQuantity { get; set; }
        public string? ThumbnailPath { get; set; }
        public bool IsApproved { get; set; }
        public int CategoryId { get; set; }
        public int VendorId { get; set; }
        public int BrandId { get; set; }

        // --- FIXED: CategoryName is now included for the frontend filters! ---
        public string CategoryName { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;

        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }

    // --- NEW: Used for the massive Walmart-style PDP ---
    public class ProductDetailDto : ProductDto
    {
        public bool IsFreeShipping { get; set; }
        public bool IsPickupAvailable { get; set; }

        // --- FIXED: The specific fields needed for the Angular UI Progress Bars ---
        public double RecommendedPercentage { get; set; }

        // A dictionary mapping the Star Rating (1-5) to the Count of how many reviews have that rating
        public Dictionary<int, int> RatingCounts { get; set; } = new Dictionary<int, int>();

        public List<string> GalleryImages { get; set; } = new();
        public List<string> KeyFeatures { get; set; } = new();
        public Dictionary<string, string> Specifications { get; set; } = new();
    }

    // Used for receiving data FROM Swagger or the Admin Panel (POST)
    public class ProductCreateDto
    {
        [Required(ErrorMessage = "Product Name is required.")]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Slug is required for URL generation.")]
        [MaxLength(200)]
        public string Slug { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 1000000)]
        public decimal BasePrice { get; set; }

        [Required]
        [Range(0, 10000)]
        public int StockQuantity { get; set; }

        public string? ThumbnailPath { get; set; }

        public bool IsApproved { get; set; } = true;

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int VendorId { get; set; }

        [Required]
        public int BrandId { get; set; }
    }

    // Used for updating existing data (PUT)
    public class ProductUpdateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Slug { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 1000000)]
        public decimal BasePrice { get; set; }

        [Required]
        [Range(0, 10000)]
        public int StockQuantity { get; set; }

        public string? ThumbnailPath { get; set; }

        public bool IsApproved { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int VendorId { get; set; }

        [Required]
        public int BrandId { get; set; }
    }
}
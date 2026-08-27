using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema; // <-- NEW: Required for Data Annotations

namespace RxMartBd.Core.Entities
{
    public class Review : BaseEntity
    {
        public int ProductId { get; set; }
        public int UserId { get; set; }
        public int Rating { get; set; } // e.g., 1 to 5
        public string? Comment { get; set; }
        public bool IsVerifiedPurchase { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties

        [ForeignKey("ProductId")] // <-- FIXED: Explicitly tells EF Core to use your ProductId column!
        public Product Product { get; set; } = null!;

        public User User { get; set; } = null!;

        // --- NEW: The collection of images uploaded by the user ---
        public ICollection<ReviewImage> Images { get; set; } = new List<ReviewImage>();
    }
}
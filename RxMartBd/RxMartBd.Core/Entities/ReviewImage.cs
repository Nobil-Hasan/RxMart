using System;

namespace RxMartBd.Core.Entities
{
    public class ReviewImage : BaseEntity
    {
        public int ReviewId { get; set; }

        // This will store the URL/Path to the image (e.g., "/uploads/reviews/img123.jpg")
        public string ImagePath { get; set; } = string.Empty;

        // Navigation Property back to the parent Review
        public Review Review { get; set; } = null!;
    }
}
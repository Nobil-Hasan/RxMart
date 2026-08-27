using System.ComponentModel.DataAnnotations;

namespace RxMartBd.Services.DTOs
{
    public class PromotionDto
    {
        public int Id { get; set; }
        public string OfferName { get; set; } = string.Empty;
        public string CouponCode { get; set; } = string.Empty;
        public string DiscountType { get; set; } = string.Empty;
        public decimal DiscountValue { get; set; }
        public int RequiredQty { get; set; }
        public int FreeQty { get; set; }
        public bool IsActive { get; set; }

        // Added Visual Fields
        public string Tagline { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string CtaText { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string BgColor { get; set; } = string.Empty;

        // Bento Box Field
        public string SizeType { get; set; } = string.Empty;
    }

    public class PromotionCreateDto
    {
        [Required(ErrorMessage = "Offer Name is required.")]
        [MaxLength(100)]
        public string OfferName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Coupon Code is required.")]
        [MaxLength(50)]
        public string CouponCode { get; set; } = string.Empty;

        [Required]
        public string DiscountType { get; set; } = "Percentage";

        [Required]
        [Range(0.01, 100000, ErrorMessage = "Discount value must be greater than zero.")]
        public decimal DiscountValue { get; set; }

        public int RequiredQty { get; set; } = 0;
        public int FreeQty { get; set; } = 0;
        public bool IsActive { get; set; } = true;

        // Added Visual Fields
        public string Tagline { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string CtaText { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string BgColor { get; set; } = "#0071dc";

        // Bento Box Field
        public string SizeType { get; set; } = "Small";
    }

    public class PromotionUpdateDto
    {
        [Required]
        [MaxLength(100)]
        public string OfferName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string CouponCode { get; set; } = string.Empty;

        [Required]
        public string DiscountType { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 100000)]
        public decimal DiscountValue { get; set; }

        public int RequiredQty { get; set; }
        public int FreeQty { get; set; }
        public bool IsActive { get; set; }

        // Added Visual Fields
        public string Tagline { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string CtaText { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string BgColor { get; set; } = string.Empty;

        // Bento Box Field
        public string SizeType { get; set; } = string.Empty;
    }
}
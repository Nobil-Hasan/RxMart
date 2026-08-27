using System.ComponentModel.DataAnnotations;

namespace RxMartBd.Services.DTOs
{
    public class VendorDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string ShopName { get; set; } = string.Empty;
        public string VerificationStatus { get; set; } = string.Empty;
    }

    public class VendorCreateDto
    {
        [Required]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Shop Name is required.")]
        [MaxLength(150)]
        public string ShopName { get; set; } = string.Empty;

        public string? TradeLicense { get; set; }
        public string? NIDNumber { get; set; }
    }

    public class VendorUpdateDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(150)]
        public string ShopName { get; set; } = string.Empty;

        public string? TradeLicense { get; set; }
        public string? NIDNumber { get; set; }
    }
}
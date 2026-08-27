using System.ComponentModel.DataAnnotations;

namespace RxMartBd.Services.DTOs
{
    public class BrandDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? BrandStory { get; set; }
        public string? LogoPath { get; set; }
    }

    public class BrandCreateDto
    {
        [Required(ErrorMessage = "Brand Name is required.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? BrandStory { get; set; }
        public string? LogoPath { get; set; }
    }

    public class BrandUpdateDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? BrandStory { get; set; }
        public string? LogoPath { get; set; }
    }
}
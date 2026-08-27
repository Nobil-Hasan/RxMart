using System.ComponentModel.DataAnnotations;

namespace RxMartBd.Services.DTOs
{
    public class CmsContentDto
    {
        public int Id { get; set; }
        public string SectionKey { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string BodyContent { get; set; } = string.Empty;
    }

    public class CmsContentCreateDto
    {
        [Required(ErrorMessage = "Section Key is required (e.g., 'home_slider_1').")]
        [MaxLength(100)]
        public string SectionKey { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string BodyContent { get; set; } = string.Empty;
    }

    public class CmsContentUpdateDto
    {
        [Required]
        [MaxLength(100)]
        public string SectionKey { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string BodyContent { get; set; } = string.Empty;
    }
}
using System.ComponentModel.DataAnnotations;

namespace RxMartBd.Services.DTOs
{
    // Used for returning data TO the user (GET) - NOW SUPPORTS NESTING!
    public class CategoryDto
    {
        public int Id { get; set; }
        public int? ParentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? ImagePath { get; set; }

        // This is the magic line that builds the JSON tree
        public List<CategoryDto> SubCategories { get; set; } = new List<CategoryDto>();
    }

    // Used for receiving data FROM the user (POST)
    public class CategoryCreateDto
    {
        public int? ParentId { get; set; }

        [Required(ErrorMessage = "Category Name is required.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Slug { get; set; } = string.Empty;

        public string? ImagePath { get; set; }
    }

    // Used for updating existing data (PUT)
    public class CategoryUpdateDto
    {
        public int? ParentId { get; set; }

        [Required(ErrorMessage = "Category Name is required.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Slug { get; set; } = string.Empty;

        public string? ImagePath { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
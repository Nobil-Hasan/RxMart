using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RxMartBd.Core.Entities
{
    public class ProductFaq
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } = null!; // FIX: Silences the warning

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!; // FIX: Silences the warning

        [Required]
        [StringLength(1000)]
        public string QuestionText { get; set; } = string.Empty; // FIX: Initializes with empty string

        public string? AnswerText { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? AnsweredAt { get; set; }

        // --- NEW: Status for Admin to Show or Hide the FAQ ---
        public bool IsVisible { get; set; } = true;
    }
}
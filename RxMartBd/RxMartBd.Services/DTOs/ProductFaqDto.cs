using System;
using System.ComponentModel.DataAnnotations;

namespace RxMartBd.Core.DTOs // Adjust namespace if needed
{
    public class FaqResponseDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string QuestionText { get; set; } = string.Empty;
        public string? AnswerText { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SubmitQuestionDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Question must be between 5 and 1000 characters.")]
        public string QuestionText { get; set; } = string.Empty;
    }

    public class SubmitAnswerDto
    {
        [Required]
        public string AnswerText { get; set; } = string.Empty;
    }
}
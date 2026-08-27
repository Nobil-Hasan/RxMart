using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using RxMartBd.Core.DTOs; // Adjust if your namespace is different
using RxMartBd.Services.Interfaces; // Adjust if your namespace is different

namespace RxMartBd.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FaqController : ControllerBase
    {
        private readonly IProductFaqService _faqService;

        public FaqController(IProductFaqService faqService)
        {
            _faqService = faqService;
        }

        // --- 1. GET ALL FAQS FOR A PRODUCT ---
        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetProductFaqs(int productId)
        {
            var faqs = await _faqService.GetFaqsByProductIdAsync(productId);
            return Ok(faqs);
        }

        // --- 2. CUSTOMER ASKS A QUESTION ---
        [HttpPost("ask")]
        [Authorize] // Requires the user to be logged in
        public async Task<IActionResult> AskQuestion([FromBody] SubmitQuestionDto dto)
        {
            // Extract the UserId securely from the JWT Token (Assuming it's stored as an int in NameIdentifier)
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Invalid user token. Please log in again." });
            }

            var success = await _faqService.AskQuestionAsync(userId, dto);
            if (!success)
            {
                return BadRequest(new { message = "Failed to submit your question. Please try again." });
            }

            return Ok(new { message = "Your question has been submitted successfully!" });
        }

        // --- 3. ADMIN ANSWERS A QUESTION ---
        [HttpPatch("{id}/answer")]
        [Authorize(Roles = "Admin")] // Strictly protects this route so only Admins can answer
        public async Task<IActionResult> AnswerQuestion(int id, [FromBody] SubmitAnswerDto dto)
        {
            var success = await _faqService.AnswerQuestionAsync(id, dto);
            if (!success)
            {
                return NotFound(new { message = "Question not found or failed to save answer." });
            }

            return Ok(new { message = "Answer posted successfully!" });
        }
    }
}
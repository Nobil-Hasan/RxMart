using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxMartBd.Services.DTOs;
using RxMartBd.Services.Interfaces;
using System.Security.Claims;
using System.Threading.Tasks;

namespace RxMartBd.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        // GET: api/Reviews/product/5 (Public)
        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetReviewsForProduct(int productId)
        {
            var reviews = await _reviewService.GetReviewsByProductIdAsync(productId);
            return Ok(reviews);
        }

        // POST: api/Reviews (Secured - Logged in users only)
        [HttpPost]
        [Authorize]
        // --- FIXED: Changed [FromBody] to [FromForm] to accept multipart/form-data (Files) ---
        public async Task<IActionResult> AddReview([FromForm] ReviewCreateDto createDto)
        {
            var userId = GetUserId();
            if (userId == 0) return Unauthorized(new { Message = "Invalid user token." });

            var review = await _reviewService.AddReviewAsync(userId, createDto);

            return CreatedAtAction(nameof(GetReviewsForProduct), new { productId = review.ProductId }, review);
        }

        // PUT: api/Reviews/5 (Secured - Users can only update their OWN reviews)
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateReview(int id, [FromBody] ReviewUpdateDto updateDto)
        {
            var userId = GetUserId();
            if (userId == 0) return Unauthorized();

            var updatedReview = await _reviewService.UpdateReviewAsync(id, userId, updateDto);

            if (updatedReview == null)
            {
                return NotFound(new { Message = "Review not found or you don't have permission to update it." });
            }

            return Ok(updatedReview);
        }

        // DELETE: api/Reviews/5 (Secured - Users can only delete their OWN reviews)
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var userId = GetUserId();
            if (userId == 0) return Unauthorized();

            var success = await _reviewService.DeleteReviewAsync(id, userId);

            if (!success)
            {
                return NotFound(new { Message = "Review not found or you don't have permission to delete it." });
            }

            return NoContent();
        }

        // --- HELPER METHOD ---
        // Securely extracts the UserId from the logged-in user's JWT Token
        private int GetUserId()
        {
            // Looks for the standard NameIdentifier claim, or falls back to a custom "id" claim
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("id");

            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId;
            }
            return 0; // Failsafe
        }
    }
}
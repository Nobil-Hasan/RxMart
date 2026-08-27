using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxMartBd.Services.DTOs;
using RxMartBd.Services.Interfaces;

namespace RxMartBd.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PromotionsController : ControllerBase
    {
        private readonly IPromotionService _promotionService;

        public PromotionsController(IPromotionService promotionService)
        {
            _promotionService = promotionService;
        }

        // GET: api/Promotions (Admin view - gets everything)
        [HttpGet]
        public async Task<IActionResult> GetPromotions()
        {
            var promotions = await _promotionService.GetAllPromotionsAsync();
            return Ok(promotions);
        }

        // GET: api/Promotions/active (Public - Angular fetches this for the Bento Box!)
        [HttpGet("active")]
        public async Task<IActionResult> GetActivePromotions()
        {
            var promotions = await _promotionService.GetActivePromotionsAsync();
            return Ok(promotions);
        }

        // GET: api/Promotions/5 (Public)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPromotion(int id)
        {
            var promotion = await _promotionService.GetPromotionByIdAsync(id);
            if (promotion == null) return NotFound();
            return Ok(promotion);
        }

        // POST: api/Promotions (Secured!)
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreatePromotion([FromBody] PromotionCreateDto createDto)
        {
            var createdPromotion = await _promotionService.CreatePromotionAsync(createDto);
            return CreatedAtAction(nameof(GetPromotion), new { id = createdPromotion.Id }, createdPromotion);
        }

        // PUT: api/Promotions/5 (Secured!)
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdatePromotion(int id, [FromBody] PromotionUpdateDto updateDto)
        {
            var success = await _promotionService.UpdatePromotionAsync(id, updateDto);
            if (!success) return NotFound();
            return NoContent();
        }

        // DELETE: api/Promotions/5 (Secured!)
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeletePromotion(int id)
        {
            var success = await _promotionService.DeletePromotionAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
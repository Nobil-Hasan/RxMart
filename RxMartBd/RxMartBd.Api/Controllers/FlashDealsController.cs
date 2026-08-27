using Microsoft.AspNetCore.Mvc;
using RxMartBd.Services.Interfaces;
using System.Threading.Tasks;

namespace RxMartBd.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlashDealsController : ControllerBase
    {
        private readonly IFlashDealService _flashDealService;

        public FlashDealsController(IFlashDealService flashDealService)
        {
            _flashDealService = flashDealService;
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveFlashDeal()
        {
            var activeDeal = await _flashDealService.GetActiveFlashDealAsync();

            // If there is no active deal running right now, we return a 204 No Content
            // Your Angular frontend will read this and simply hide the Flash Deal banner!
            if (activeDeal == null)
            {
                return NoContent();
            }

            return Ok(activeDeal);
        }
    }
}
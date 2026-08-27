using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using RxMartBd.Services.DTOs;
using RxMartBd.Services.Interfaces;

namespace RxMartBd.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateOrder([FromBody] CheckoutRequestDto payload)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Hardcoded UserId for testing until auth is wired up
                payload.UserId = 1;

                var newOrder = await _orderService.CreateOrderAsync(payload);

                return Ok(new
                {
                    message = "Order placed successfully!",
                    orderId = newOrder.Id,
                    orderNumber = newOrder.OrderNumber
                });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while placing the order.", error = ex.Message });
            }
        }
    }
}
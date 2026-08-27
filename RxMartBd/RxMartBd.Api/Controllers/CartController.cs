using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxMartBd.Services;
using RxMartBd.Services.DTOs;

namespace RxMartBd.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // CRITICAL: Only logged-in users can have a database cart!
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        [HttpGet]
        public async Task<ActionResult<CartDto>> GetMyCart()
        {
            var cart = await _cartService.GetCartByUserIdAsync(GetUserId());
            return Ok(cart);
        }

        [HttpPost("add")]
        public async Task<ActionResult<CartDto>> AddToCart([FromBody] AddToCartDto dto)
        {
            var updatedCart = await _cartService.AddItemToCartAsync(GetUserId(), dto);
            return Ok(updatedCart);
        }

        // --- ADDED: The Update Quantity Endpoint ---
        [HttpPut("update-quantity")]
        public async Task<ActionResult<CartDto>> UpdateQuantity([FromBody] UpdateCartQuantityDto dto)
        {
            // Security check: If the UI or a direct API call tries to send 0 or negative, remove the item.
            if (dto.Quantity <= 0)
            {
                var cartAfterRemoval = await _cartService.RemoveItemFromCartAsync(GetUserId(), dto.CartItemId);
                return Ok(cartAfterRemoval);
            }

            var updatedCart = await _cartService.UpdateItemQuantityAsync(GetUserId(), dto);
            return Ok(updatedCart);
        }

        [HttpDelete("remove/{cartItemId}")]
        public async Task<ActionResult<CartDto>> RemoveFromCart(int cartItemId)
        {
            var updatedCart = await _cartService.RemoveItemFromCartAsync(GetUserId(), cartItemId);
            return Ok(updatedCart);
        }
    }
}
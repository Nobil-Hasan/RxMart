using System.Threading.Tasks;
using RxMartBd.Services.DTOs;

namespace RxMartBd.Services
{
    public interface ICartService
    {
        Task<CartDto> GetCartByUserIdAsync(int userId);
        Task<CartDto> AddItemToCartAsync(int userId, AddToCartDto dto);
        Task<CartDto> RemoveItemFromCartAsync(int userId, int cartItemId);

        // --- ADDED: The contract for updating quantity ---
        Task<CartDto> UpdateItemQuantityAsync(int userId, UpdateCartQuantityDto dto);
    }
}
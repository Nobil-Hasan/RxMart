using System.Collections.Generic;
using System.Threading.Tasks;
using RxMartBd.Services.DTOs;

namespace RxMartBd.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDetailDto?> GetProductByIdAsync(int id);

        // --- NEW: Method to fetch similar items in the same category ---
        Task<IEnumerable<ProductDto>> GetSimilarProductsAsync(int productId, int categoryId);

        // --- CLEANED: Contract reverted to a simple, fast text search! ---
        Task<IEnumerable<ProductDto>> SearchProductsAsync(string query);
    }
}
using System.Collections.Generic;
using System.Threading.Tasks;
using RxMartBd.Services.DTOs;

namespace RxMartBd.Services.Interfaces
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewDto>> GetReviewsByProductIdAsync(int productId);
        Task<ReviewDto> AddReviewAsync(int userId, ReviewCreateDto createDto);
        Task<ReviewDto?> UpdateReviewAsync(int reviewId, int userId, ReviewUpdateDto updateDto);
        Task<bool> DeleteReviewAsync(int reviewId, int userId);
    }
}
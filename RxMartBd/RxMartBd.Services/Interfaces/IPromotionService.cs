using RxMartBd.Services.DTOs;

namespace RxMartBd.Services.Interfaces
{
    public interface IPromotionService
    {
        Task<IReadOnlyList<PromotionDto>> GetAllPromotionsAsync();
        Task<IReadOnlyList<PromotionDto>> GetActivePromotionsAsync(); // The magic method for the Bento Box!
        Task<PromotionDto> GetPromotionByIdAsync(int id);
        Task<PromotionDto> CreatePromotionAsync(PromotionCreateDto createDto);
        Task<bool> UpdatePromotionAsync(int id, PromotionUpdateDto updateDto);
        Task<bool> DeletePromotionAsync(int id);
    }
}
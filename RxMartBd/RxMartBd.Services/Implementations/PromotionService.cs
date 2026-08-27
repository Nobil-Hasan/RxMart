using AutoMapper;
using RxMartBd.Core.Entities;
using RxMartBd.Core.Interfaces;
using RxMartBd.Services.DTOs;
using RxMartBd.Services.Interfaces;

namespace RxMartBd.Services.Implementations
{
    public class PromotionService : IPromotionService
    {
        private readonly IGenericRepository<Promotion> _promoRepo;
        private readonly IMapper _mapper;

        public PromotionService(IGenericRepository<Promotion> promoRepo, IMapper mapper)
        {
            _promoRepo = promoRepo;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<PromotionDto>> GetAllPromotionsAsync()
        {
            var promotions = await _promoRepo.ListAllAsync();
            return _mapper.Map<IReadOnlyList<PromotionDto>>(promotions);
        }

        public async Task<IReadOnlyList<PromotionDto>> GetActivePromotionsAsync()
        {
            // We fetch everything, but only return the active ones to the Angular frontend
            var promotions = await _promoRepo.ListAllAsync();
            var activePromotions = promotions.Where(p => p.IsActive).ToList();
            return _mapper.Map<IReadOnlyList<PromotionDto>>(activePromotions);
        }

        public async Task<PromotionDto> GetPromotionByIdAsync(int id)
        {
            var promotion = await _promoRepo.GetByIdAsync(id);
            if (promotion == null) return null;
            return _mapper.Map<PromotionDto>(promotion);
        }

        public async Task<PromotionDto> CreatePromotionAsync(PromotionCreateDto createDto)
        {
            var promotion = _mapper.Map<Promotion>(createDto);
            var createdPromotion = await _promoRepo.AddAsync(promotion);
            return _mapper.Map<PromotionDto>(createdPromotion);
        }

        public async Task<bool> UpdatePromotionAsync(int id, PromotionUpdateDto updateDto)
        {
            var existingPromotion = await _promoRepo.GetByIdAsync(id);
            if (existingPromotion == null) return false;

            _mapper.Map(updateDto, existingPromotion);
            await _promoRepo.UpdateAsync(existingPromotion);
            return true;
        }

        public async Task<bool> DeletePromotionAsync(int id)
        {
            var existingPromotion = await _promoRepo.GetByIdAsync(id);
            if (existingPromotion == null) return false;

            await _promoRepo.DeleteAsync(existingPromotion);
            return true;
        }
    }
}
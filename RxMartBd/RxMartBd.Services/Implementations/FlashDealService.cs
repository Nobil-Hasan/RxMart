using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RxMartBd.Data.Context;
using RxMartBd.Services.DTOs;
using RxMartBd.Services.Interfaces;

namespace RxMartBd.Services.Implementations
{
    public class FlashDealService : IFlashDealService
    {
        private readonly RxMartDbContext _context;

        public FlashDealService(RxMartDbContext context)
        {
            _context = context;
        }

        public async Task<FlashDealDto?> GetActiveFlashDealAsync()
        {
            // Always use UTC for time-sensitive server operations to avoid timezone bugs
            var currentTime = DateTime.UtcNow;

            // Find the active deal that is currently running
            var activeDeal = await _context.FlashDeals
                .Include(fd => fd.FlashDealItems)
                    .ThenInclude(fdi => fdi.Product)
                        .ThenInclude(p => p.Reviews) // Needed to calculate the stars!
                .Where(fd => fd.IsActive && fd.StartTime <= currentTime && fd.EndTime > currentTime)
                .OrderBy(fd => fd.EndTime) // If multiple exist, grab the one ending soonest
                .FirstOrDefaultAsync();

            if (activeDeal == null)
            {
                return null; // No active deals right now
            }

            // Map it to our sleek DTO
            return new FlashDealDto
            {
                Id = activeDeal.Id,
                Title = activeDeal.Title,

                // --- FIXED: Forcing UTC Kind so Angular doesn't shift the timezone! ---
                StartTime = DateTime.SpecifyKind(activeDeal.StartTime, DateTimeKind.Utc),
                EndTime = DateTime.SpecifyKind(activeDeal.EndTime, DateTimeKind.Utc),

                Items = activeDeal.FlashDealItems
                    .Where(fdi => fdi.Product.IsApproved) // Double-check safety
                    .Select(fdi => new FlashDealItemDto
                    {
                        ProductId = fdi.ProductId,
                        ProductName = fdi.Product.Name,
                        ProductSlug = fdi.Product.Slug,
                        ThumbnailPath = fdi.Product.ThumbnailPath,
                        OriginalPrice = fdi.Product.BasePrice,
                        SpecialPrice = fdi.SpecialPrice,
                        DiscountPercentage = fdi.DiscountPercentage,
                        AvailableQuantity = fdi.AvailableQuantity,

                        // FIXED: Added a safety check to prevent a Divide-By-Zero frontend crash!
                        // If it's an old deal where InitialQuantity is 0, it falls back to AvailableQuantity.
                        InitialQuantity = fdi.InitialQuantity > 0 ? fdi.InitialQuantity : fdi.AvailableQuantity,

                        AverageRating = fdi.Product.Reviews.Any() ? fdi.Product.Reviews.Average(r => r.Rating) : 0,
                        ReviewCount = fdi.Product.Reviews.Count
                    }).ToList()
            };
        }
    }
}
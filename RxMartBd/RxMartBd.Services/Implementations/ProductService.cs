using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RxMartBd.Data.Context;
using RxMartBd.Services.DTOs;
using RxMartBd.Services.Interfaces;

namespace RxMartBd.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly RxMartDbContext _context;

        public ProductService(RxMartDbContext context)
        {
            _context = context;
        }

        // --- Helper method to grab active flash deal prices ---
        private async Task<Dictionary<int, decimal>> GetActiveFlashDealPricesAsync()
        {
            var activeDeal = await _context.FlashDeals
                .Include(f => f.FlashDealItems)
                .FirstOrDefaultAsync(f => f.EndTime > DateTime.UtcNow);

            if (activeDeal == null) return new Dictionary<int, decimal>();

            return activeDeal.FlashDealItems.ToDictionary(x => x.ProductId, x => x.SpecialPrice);
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _context.Products
                .Where(p => p.IsApproved)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Slug = p.Slug,
                    Description = p.Description,
                    BasePrice = p.BasePrice,
                    StockQuantity = p.StockQuantity,
                    ThumbnailPath = p.ThumbnailPath,
                    IsApproved = p.IsApproved,
                    CategoryId = p.CategoryId,
                    VendorId = p.VendorId,
                    BrandId = p.BrandId,
                    CategoryName = p.Category.Name,
                    BrandName = p.Brand.Name,
                    AverageRating = p.Reviews.Any() ? p.Reviews.Average(r => r.Rating) : 0,
                    ReviewCount = p.Reviews.Count
                }).ToListAsync();

            // --- FIXED: GLOBAL PRICE OVERRIDE ---
            var flashPrices = await GetActiveFlashDealPricesAsync();
            foreach (var p in products)
            {
                if (flashPrices.TryGetValue(p.Id, out var specialPrice))
                {
                    p.SpecialPrice = specialPrice; // Populate the sale price

                    // Calculate the discount percentage dynamically
                    if (p.BasePrice > 0)
                    {
                        p.DiscountPercentage = Math.Round((double)((p.BasePrice - specialPrice) / p.BasePrice * 100), 2);
                    }
                }
            }

            return products;
        }

        public async Task<ProductDetailDto?> GetProductByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.KeyFeatures)
                .Include(p => p.Specifications)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return null;

            var ratings = await _context.Reviews
                .Where(r => r.ProductId == id)
                .Select(r => r.Rating)
                .ToListAsync();

            var ratingCounts = new Dictionary<int, int> { { 5, 0 }, { 4, 0 }, { 3, 0 }, { 2, 0 }, { 1, 0 } };
            int recommendedCount = 0;

            foreach (var rating in ratings)
            {
                if (ratingCounts.ContainsKey(rating)) ratingCounts[rating]++;
                if (rating >= 4) recommendedCount++;
            }

            double recommendedPercentage = ratings.Count > 0
                ? Math.Round(((double)recommendedCount / ratings.Count) * 100, 2)
                : 0;

            var dto = new ProductDetailDto
            {
                Id = product.Id,
                Name = product.Name,
                Slug = product.Slug,
                Description = product.Description,
                BasePrice = product.BasePrice,
                StockQuantity = product.StockQuantity,
                ThumbnailPath = product.ThumbnailPath,
                IsApproved = product.IsApproved,
                CategoryId = product.CategoryId,
                VendorId = product.VendorId,
                BrandId = product.BrandId,
                CategoryName = product.Category?.Name ?? "Unknown Category",
                BrandName = product.Brand?.Name ?? "Unknown Brand",
                AverageRating = product.AverageRating,
                ReviewCount = product.ReviewCount,
                IsFreeShipping = product.IsFreeShipping,
                IsPickupAvailable = product.IsPickupAvailable,
                RecommendedPercentage = recommendedPercentage,
                RatingCounts = ratingCounts,
                GalleryImages = product.Images.Select(i => i.ImagePath).ToList(),
                KeyFeatures = product.KeyFeatures.Select(f => f.FeatureText).ToList(),
                Specifications = product.Specifications.ToDictionary(s => s.SpecName, s => s.SpecValue)
            };

            // --- FIXED: GLOBAL PRICE OVERRIDE ---
            var flashPrices = await GetActiveFlashDealPricesAsync();
            if (flashPrices.TryGetValue(dto.Id, out var specialPrice))
            {
                dto.SpecialPrice = specialPrice; // Populate the sale price

                // Calculate the discount percentage dynamically
                if (dto.BasePrice > 0)
                {
                    dto.DiscountPercentage = Math.Round((double)((dto.BasePrice - specialPrice) / dto.BasePrice * 100), 2);
                }
            }

            return dto;
        }

        public async Task<IEnumerable<ProductDto>> GetSimilarProductsAsync(int productId, int categoryId)
        {
            var products = await _context.Products
                .Where(p => p.CategoryId == categoryId && p.Id != productId && p.IsApproved)
                .Take(4)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Slug = p.Slug,
                    Description = p.Description,
                    BasePrice = p.BasePrice,
                    StockQuantity = p.StockQuantity,
                    ThumbnailPath = p.ThumbnailPath,
                    IsApproved = p.IsApproved,
                    CategoryId = p.CategoryId,
                    VendorId = p.VendorId,
                    BrandId = p.BrandId,
                    CategoryName = p.Category.Name,
                    BrandName = p.Brand.Name,
                    AverageRating = p.Reviews.Any() ? p.Reviews.Average(r => r.Rating) : 0,
                    ReviewCount = p.Reviews.Count
                })
                .ToListAsync();

            // --- FIXED: GLOBAL PRICE OVERRIDE ---
            var flashPrices = await GetActiveFlashDealPricesAsync();
            foreach (var p in products)
            {
                if (flashPrices.TryGetValue(p.Id, out var specialPrice))
                {
                    p.SpecialPrice = specialPrice; // Populate the sale price

                    // Calculate the discount percentage dynamically
                    if (p.BasePrice > 0)
                    {
                        p.DiscountPercentage = Math.Round((double)((p.BasePrice - specialPrice) / p.BasePrice * 100), 2);
                    }
                }
            }

            return products;
        }

        public async Task<IEnumerable<ProductDto>> SearchProductsAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return new List<ProductDto>();
            }

            var products = await _context.Products
                .Where(p => p.IsApproved && p.Name.Contains(query))
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Slug = p.Slug,
                    Description = p.Description,
                    BasePrice = p.BasePrice,
                    StockQuantity = p.StockQuantity,
                    ThumbnailPath = p.ThumbnailPath,
                    IsApproved = p.IsApproved,
                    CategoryId = p.CategoryId,
                    VendorId = p.VendorId,
                    BrandId = p.BrandId,
                    CategoryName = p.Category.Name,
                    BrandName = p.Brand.Name,
                    AverageRating = p.Reviews.Any() ? p.Reviews.Average(r => r.Rating) : 0,
                    ReviewCount = p.Reviews.Count
                })
                .ToListAsync();

            // --- FIXED: GLOBAL PRICE OVERRIDE ---
            var flashPrices = await GetActiveFlashDealPricesAsync();
            foreach (var p in products)
            {
                if (flashPrices.TryGetValue(p.Id, out var specialPrice))
                {
                    p.SpecialPrice = specialPrice; // Populate the sale price

                    // Calculate the discount percentage dynamically
                    if (p.BasePrice > 0)
                    {
                        p.DiscountPercentage = Math.Round((double)((p.BasePrice - specialPrice) / p.BasePrice * 100), 2);
                    }
                }
            }

            return products;
        }
    }
}
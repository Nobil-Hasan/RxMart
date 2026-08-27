using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting; // --- NEW: Required to find the wwwroot folder ---
using Microsoft.EntityFrameworkCore;
using RxMartBd.Core.Entities;
using RxMartBd.Data.Context;
using RxMartBd.Services.DTOs;
using RxMartBd.Services.Interfaces;

namespace RxMartBd.Services.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly RxMartDbContext _context;
        private readonly IWebHostEnvironment _env; // --- NEW: Injected to handle file paths ---

        public ReviewService(RxMartDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IEnumerable<ReviewDto>> GetReviewsByProductIdAsync(int productId)
        {
            return await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Images) // --- NEW: Include the images table ---
                .Where(r => r.ProductId == productId)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    ProductId = r.ProductId,
                    UserId = r.UserId,
                    UserName = r.User.FullName,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    IsVerifiedPurchase = r.IsVerifiedPurchase,
                    CreatedAt = r.CreatedAt,
                    // --- NEW: Map the image paths to the DTO ---
                    ImagePaths = r.Images.Select(i => i.ImagePath).ToList()
                })
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<ReviewDto> AddReviewAsync(int userId, ReviewCreateDto createDto)
        {
            var review = new Review
            {
                ProductId = createDto.ProductId,
                UserId = userId,
                Rating = createDto.Rating,
                Comment = createDto.Comment,
                CreatedAt = DateTime.UtcNow,
                IsVerifiedPurchase = false
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync(); // Save first to generate the Review.Id

            // --- NEW: The File Upload Engine ---
            if (createDto.Images != null && createDto.Images.Any())
            {
                // Define where the files will be saved: wwwroot/uploads/reviews
                // --- FIXED: Fallback to ContentRootPath if WebRootPath is null ---
                var webRootPath = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
                var uploadsFolder = Path.Combine(webRootPath, "uploads", "reviews");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                foreach (var file in createDto.Images)
                {
                    if (file.Length > 0)
                    {
                        // Generate a unique filename so users don't overwrite each other's "image1.jpg"
                        var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        // Save the physical file to the server
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }

                        // Save the file path to the database
                        var reviewImage = new ReviewImage
                        {
                            ReviewId = review.Id,
                            ImagePath = $"/uploads/reviews/{uniqueFileName}"
                        };

                        _context.ReviewImages.Add(reviewImage);
                    }
                }
                await _context.SaveChangesAsync();
            }

            // ⚡ THE RECALCULATION ENGINE TRIGGERS ⚡
            await UpdateProductRatingAsync(createDto.ProductId);

            // Fetch the completed review (with the new images) to send back to Angular
            return await _context.Reviews
                .Include(r => r.Images)
                .Where(r => r.Id == review.Id)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    ProductId = r.ProductId,
                    UserId = r.UserId,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    IsVerifiedPurchase = r.IsVerifiedPurchase,
                    CreatedAt = r.CreatedAt,
                    ImagePaths = r.Images.Select(i => i.ImagePath).ToList()
                }).FirstAsync();
        }

        public async Task<ReviewDto?> UpdateReviewAsync(int reviewId, int userId, ReviewUpdateDto updateDto)
        {
            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId && r.UserId == userId);

            if (review == null) return null;

            review.Rating = updateDto.Rating;
            review.Comment = updateDto.Comment;

            await _context.SaveChangesAsync();

            await UpdateProductRatingAsync(review.ProductId);

            return new ReviewDto
            {
                Id = review.Id,
                ProductId = review.ProductId,
                UserId = review.UserId,
                Rating = review.Rating,
                Comment = review.Comment,
                IsVerifiedPurchase = review.IsVerifiedPurchase,
                CreatedAt = review.CreatedAt
            };
        }

        public async Task<bool> DeleteReviewAsync(int reviewId, int userId)
        {
            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId && r.UserId == userId);

            if (review == null) return false;

            int productId = review.ProductId;

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            await UpdateProductRatingAsync(productId);

            return true;
        }

        private async Task UpdateProductRatingAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return;

            var reviews = await _context.Reviews.Where(r => r.ProductId == productId).ToListAsync();

            if (reviews.Any())
            {
                product.AverageRating = Math.Round(reviews.Average(r => (double)r.Rating), 1);
                product.ReviewCount = reviews.Count;
            }
            else
            {
                product.AverageRating = 0;
                product.ReviewCount = 0;
            }

            await _context.SaveChangesAsync();
        }
    }
}
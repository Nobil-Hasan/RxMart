using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RxMartBd.Core.Entities;
using RxMartBd.Core.DTOs;
using RxMartBd.Data.Context;
using RxMartBd.Services.Interfaces;

namespace RxMartBd.Services
{
    public class ProductFaqService : IProductFaqService
    {
        private readonly RxMartDbContext _context;

        public ProductFaqService(RxMartDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FaqResponseDto>> GetFaqsByProductIdAsync(int productId)
        {
            return await _context.ProductFaqs
                .Include(f => f.User)
                // --- NEW: Added '&& f.IsVisible' to strictly enforce admin moderation ---
                .Where(f => f.ProductId == productId && f.IsVisible)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => new FaqResponseDto
                {
                    Id = f.Id,
                    UserName = f.User.FullName, // Adjust if your User property is named differently
                    QuestionText = f.QuestionText,
                    AnswerText = f.AnswerText,
                    CreatedAt = f.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<bool> AskQuestionAsync(int userId, SubmitQuestionDto dto)
        {
            var faq = new ProductFaq
            {
                ProductId = dto.ProductId,
                UserId = userId,
                QuestionText = dto.QuestionText,
                CreatedAt = DateTime.UtcNow
                // Note: IsVisible defaults to true automatically based on the Entity setup
            };

            _context.ProductFaqs.Add(faq);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> AnswerQuestionAsync(int faqId, SubmitAnswerDto dto)
        {
            var faq = await _context.ProductFaqs.FindAsync(faqId);
            if (faq == null) return false;

            faq.AnswerText = dto.AnswerText;
            faq.AnsweredAt = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
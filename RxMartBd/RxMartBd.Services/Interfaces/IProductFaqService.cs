using System.Collections.Generic;
using System.Threading.Tasks;
using RxMartBd.Core.DTOs;

namespace RxMartBd.Services.Interfaces // Adjust namespace if needed
{
    public interface IProductFaqService
    {
        Task<IEnumerable<FaqResponseDto>> GetFaqsByProductIdAsync(int productId);
        Task<bool> AskQuestionAsync(int userId, SubmitQuestionDto dto);
        Task<bool> AnswerQuestionAsync(int faqId, SubmitAnswerDto dto);
    }
}
using System.Threading.Tasks;
using RxMartBd.Services.DTOs;

namespace RxMartBd.Services.Interfaces
{
    public interface IFlashDealService
    {
        // Grabs the current active deal, or returns null if no deals are running
        Task<FlashDealDto?> GetActiveFlashDealAsync();
    }
}
using System.Threading.Tasks;
using RxMartBd.Services.DTOs;
using RxMartBd.Core.Entities;

namespace RxMartBd.Services.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(CheckoutRequestDto checkoutData);
    }
}
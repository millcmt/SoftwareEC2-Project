using PrimeSoftSolutions.Models;
using PrimeSoftSolutions.ViewModels;

namespace PrimeSoftSolutions.Services.Interfaces
{
    public interface IOrderService
    {
        Task<int> CreateOrderAsync(int userId, CheckoutViewModel model);
        Task<Order?> GetOrderByIdAsync(int id, int userId);
        Task<List<Order>> GetCustomerOrdersAsync(int userId);
        Task<OrderDetailsViewModel?> GetOrderDetailsAsync(int id, int userId);
    }
}
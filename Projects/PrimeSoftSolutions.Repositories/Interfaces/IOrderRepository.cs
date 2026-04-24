using PrimeSoftSolutions.Models;

namespace PrimeSoftSolutions.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task AddOrderAsync(Order order);
        Task AddOrderItemsAsync(List<OrderItem> items);
        Task SaveChangesAsync();
        Task<Order?> GetOrderByIdAsync(int id);
        Task<Order?> GetOrderWithItemsAsync(int id);
        Task<List<Order>> GetOrdersByCustomerIdAsync(int userId);
        Task<List<OrderItem>> GetOrderItemsAsync(int orderId);
    }
}
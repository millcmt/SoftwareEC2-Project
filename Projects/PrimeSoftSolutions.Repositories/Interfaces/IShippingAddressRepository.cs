using PrimeSoftSolutions.Models;

namespace PrimeSoftSolutions.Repositories.Interfaces
{
    public interface IShippingAddressRepository
    {
        Task<List<ShippingAddress>> GetByCustomerIdAsync(int userId);
        Task<ShippingAddress?> GetByIdAsync(int id);
        Task<ShippingAddress?> GetDefaultAddressAsync(int userId);
        Task AddAsync(ShippingAddress address);
        Task UpdateAsync(ShippingAddress address);
        Task DeleteAsync(ShippingAddress address);
        Task SaveChangesAsync();
    }
}
using PrimeSoftSolutions.Models;
using PrimeSoftSolutions.ViewModels;

namespace PrimeSoftSolutions.Services.Interfaces
{
    public interface IShippingAddressService
    {
        Task<List<ShippingAddress>> GetCustomerAddressesAsync(int userId);
        Task<ShippingAddress?> GetAddressByIdAsync(int id, int userId);
        Task<ShippingAddress?> GetDefaultAddressAsync(int userId);
        Task AddAddressAsync(int userId, ShippingAddressViewModel model);
        Task UpdateAddressAsync(int userId, ShippingAddressViewModel model);
        Task DeleteAddressAsync(int id, int userId);
        Task SetDefaultAddressAsync(int id, int userId);
    }
}
using PrimeSoftSolutions.Models;

namespace PrimeSoftSolutions.Repositories.Interfaces
{
    public interface ICartRepository
    {
        Task<IEnumerable<CartItem>> GetCartItemsAsync(int userId);
        Task<IEnumerable<CartItem>> GetSavedItemsAsync(int userId);
        Task<CartItem?> GetByIdAsync(int cartItemId);
        Task<CartItem?> GetByUserAndPackageAsync(int userId, int softwarePackageId);
        Task AddAsync(CartItem cartItem);
        Task UpdateAsync(CartItem cartItem);
        Task DeleteAsync(int cartItemId);
        Task ClearCartAsync(int userId);
    }
}
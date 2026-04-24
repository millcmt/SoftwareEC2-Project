using PrimeSoftSolutions.Models;

namespace PrimeSoftSolutions.Services.Interfaces
{
    public interface ICartService
    {
        Task<IEnumerable<CartItem>> GetCartItemsAsync(int userId);
        Task<IEnumerable<CartItem>> GetSavedItemsAsync(int userId);
        Task AddToCartAsync(int userId, int softwarePackageId, int quantity);
        Task IncreaseQuantityAsync(int cartItemId);
        Task DecreaseQuantityAsync(int cartItemId);
        Task RemoveAsync(int cartItemId);
        Task SaveForLaterAsync(int cartItemId);
        Task MoveToCartAsync(int cartItemId);
        Task ClearCartAsync(int userId);
    }
}
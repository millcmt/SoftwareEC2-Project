using PrimeSoftSolutions.Models;
using PrimeSoftSolutions.Repositories.Interfaces;
using PrimeSoftSolutions.Services.Interfaces;

namespace PrimeSoftSolutions.Services.Implementations
{
    /// <summary>
    /// Handles cart logic for customers.
    /// </summary>
    public class CartService : ICartService
    {
        private readonly ICartRepository _repository;

        public CartService(ICartRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CartItem>> GetCartItemsAsync(int userId)
        {
            return await _repository.GetCartItemsAsync(userId);
        }

        public async Task<IEnumerable<CartItem>> GetSavedItemsAsync(int userId)
        {
            return await _repository.GetSavedItemsAsync(userId);
        }

        public async Task AddToCartAsync(int userId, int softwarePackageId, int quantity)
        {
            var existingItem = await _repository.GetByUserAndPackageAsync(userId, softwarePackageId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.IsSavedForLater = false;
                await _repository.UpdateAsync(existingItem);
            }
            else
            {
                var cartItem = new CartItem
                {
                    UserAccountId = userId,
                    SoftwarePackageId = softwarePackageId,
                    Quantity = quantity,
                    IsSavedForLater = false
                };

                await _repository.AddAsync(cartItem);
            }
        }

        public async Task IncreaseQuantityAsync(int cartItemId)
        {
            var item = await _repository.GetByIdAsync(cartItemId);
            if (item == null) return;

            item.Quantity++;
            await _repository.UpdateAsync(item);
        }

        public async Task DecreaseQuantityAsync(int cartItemId)
        {
            var item = await _repository.GetByIdAsync(cartItemId);
            if (item == null) return;

            if (item.Quantity > 1)
            {
                item.Quantity--;
                await _repository.UpdateAsync(item);
            }
        }

        public async Task RemoveAsync(int cartItemId)
        {
            await _repository.DeleteAsync(cartItemId);
        }

        public async Task SaveForLaterAsync(int cartItemId)
        {
            var item = await _repository.GetByIdAsync(cartItemId);
            if (item == null) return;

            item.IsSavedForLater = true;
            await _repository.UpdateAsync(item);
        }

        public async Task MoveToCartAsync(int cartItemId)
        {
            var item = await _repository.GetByIdAsync(cartItemId);
            if (item == null) return;

            item.IsSavedForLater = false;
            await _repository.UpdateAsync(item);
        }

        public async Task ClearCartAsync(int userId)
        {
            await _repository.ClearCartAsync(userId);
        }
    }
}
using Microsoft.EntityFrameworkCore;
using PrimeSoftSolutions.Models;
using PrimeSoftSolutions.Repositories.Data;
using PrimeSoftSolutions.Repositories.Interfaces;

namespace PrimeSoftSolutions.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly ApplicationDbContext _context;

        public CartRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CartItem>> GetCartItemsAsync(int userId)
        {
            return await _context.CartItems
                .Include(c => c.SoftwarePackage)
                .Where(c => c.UserAccountId == userId && !c.IsSavedForLater)
                .ToListAsync();
        }

        public async Task<IEnumerable<CartItem>> GetSavedItemsAsync(int userId)
        {
            return await _context.CartItems
                .Include(c => c.SoftwarePackage)
                .Where(c => c.UserAccountId == userId && c.IsSavedForLater)
                .ToListAsync();
        }

        public async Task<CartItem?> GetByIdAsync(int cartItemId)
        {
            return await _context.CartItems
                .Include(c => c.SoftwarePackage)
                .FirstOrDefaultAsync(c => c.Id == cartItemId);
        }

        public async Task<CartItem?> GetByUserAndPackageAsync(int userId, int softwarePackageId)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserAccountId == userId && c.SoftwarePackageId == softwarePackageId);
        }

        public async Task AddAsync(CartItem cartItem)
        {
            _context.CartItems.Add(cartItem);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CartItem cartItem)
        {
            _context.CartItems.Update(cartItem);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int cartItemId)
        {
            var item = await _context.CartItems.FindAsync(cartItemId);
            if (item == null) return;

            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
        }

        public async Task ClearCartAsync(int userId)
        {
            var cartItems = await _context.CartItems
                .Where(c => c.UserAccountId == userId && !c.IsSavedForLater)
                .ToListAsync();

            if (!cartItems.Any()) return;

            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();
        }
    }
}
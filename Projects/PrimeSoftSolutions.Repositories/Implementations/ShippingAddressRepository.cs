using Microsoft.EntityFrameworkCore;
using PrimeSoftSolutions.Models;
using PrimeSoftSolutions.Repositories.Data;
using PrimeSoftSolutions.Repositories.Interfaces;

namespace PrimeSoftSolutions.Repositories
{
    public class ShippingAddressRepository : IShippingAddressRepository
    {
        private readonly ApplicationDbContext _context;

        public ShippingAddressRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ShippingAddress>> GetByCustomerIdAsync(int userId)
        {
            return await _context.ShippingAddresses
                .Where(a => a.UserAccountId == userId)
                .OrderByDescending(a => a.IsDefault)
                .ThenByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<ShippingAddress?> GetByIdAsync(int id)
        {
            return await _context.ShippingAddresses.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<ShippingAddress?> GetDefaultAddressAsync(int userId)
        {
            return await _context.ShippingAddresses
                .FirstOrDefaultAsync(a => a.UserAccountId == userId && a.IsDefault);
        }

        public async Task AddAsync(ShippingAddress address)
        {
            await _context.ShippingAddresses.AddAsync(address);
        }

        public Task UpdateAsync(ShippingAddress address)
        {
            _context.ShippingAddresses.Update(address);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(ShippingAddress address)
        {
            _context.ShippingAddresses.Remove(address);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
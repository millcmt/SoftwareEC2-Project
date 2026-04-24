using Microsoft.EntityFrameworkCore;
using PrimeSoftSolutions.Models;
using PrimeSoftSolutions.Repositories.Data;
using PrimeSoftSolutions.Repositories.Interfaces;

namespace PrimeSoftSolutions.Repositories
{
    public class PaymentMethodRepository : IPaymentMethodRepository
    {
        private readonly ApplicationDbContext _context;

        public PaymentMethodRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<PaymentMethod>> GetByCustomerIdAsync(int userId)
        {
            return await _context.PaymentMethods
                .Where(p => p.UserAccountId == userId)
                .OrderByDescending(p => p.IsDefault)
                .ThenByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<PaymentMethod?> GetByIdAsync(int id)
        {
            return await _context.PaymentMethods.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<PaymentMethod?> GetDefaultPaymentMethodAsync(int userId)
        {
            return await _context.PaymentMethods
                .FirstOrDefaultAsync(p => p.UserAccountId == userId && p.IsDefault);
        }

        public async Task AddAsync(PaymentMethod paymentMethod)
        {
            await _context.PaymentMethods.AddAsync(paymentMethod);
        }

        public Task UpdateAsync(PaymentMethod paymentMethod)
        {
            _context.PaymentMethods.Update(paymentMethod);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(PaymentMethod paymentMethod)
        {
            _context.PaymentMethods.Remove(paymentMethod);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
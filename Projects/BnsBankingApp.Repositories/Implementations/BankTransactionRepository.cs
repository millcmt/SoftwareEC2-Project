using BnsBankingApp.Models;
using BnsBankingApp.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BnsBankingApp.Repositories.Implementations
{
    public class BankTransactionRepository : IBankTransactionRepository
    {
        private readonly ApplicationDbContext _context;

        public BankTransactionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(BankTransaction transaction)
        {
            await _context.BankTransactions.AddAsync(transaction);
        }

        public async Task<List<BankTransaction>> GetByCustomerIdAsync(int customerId)
        {
            return await _context.BankTransactions
                .Where(x => x.BankCustomerId == customerId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
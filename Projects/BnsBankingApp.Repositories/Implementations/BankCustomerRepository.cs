using BnsBankingApp.Models;
using BnsBankingApp.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BnsBankingApp.Repositories.Implementations
{
    public class BankCustomerRepository : IBankCustomerRepository
    {
        private readonly ApplicationDbContext _context;

        public BankCustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(BankCustomer customer)
        {
            await _context.BankCustomers.AddAsync(customer);
        }

        public async Task<BankCustomer?> GetByUserIdAsync(string userId)
        {
            return await _context.BankCustomers
                .Include(x => x.Cards)
                .Include(x => x.Transactions)
                .FirstOrDefaultAsync(x => x.UserId == userId);
        }

        public async Task<BankCustomer?> GetByIdAsync(int id)
        {
            return await _context.BankCustomers
                .Include(x => x.Cards)
                .Include(x => x.Transactions)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<BankCustomer>> GetAllAsync()
        {
            return await _context.BankCustomers
                .Include(x => x.Cards)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> CountAsync()
        {
            return await _context.BankCustomers.CountAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
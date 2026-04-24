using Microsoft.EntityFrameworkCore;
using PrimeSoftSolutions.Models;
using PrimeSoftSolutions.Repositories.Data;
using PrimeSoftSolutions.Repositories.Interfaces;

namespace PrimeSoftSolutions.Repositories.Implementations
{
    public class UserAccountRepository : IUserAccountRepository
    {
        private readonly ApplicationDbContext _context;

        public UserAccountRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserAccount?> GetByEmailAsync(string email)
        {
            return await _context.UserAccounts
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<UserAccount?> GetByIdAsync(int id)
        {
            return await _context.UserAccounts
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<UserAccount>> GetAllAsync(string? role = null)
        {
            var query = _context.UserAccounts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(role))
            {
                query = query.Where(x => x.Role == role);
            }

            return await query
                .OrderBy(x => x.FirstName)
                .ThenBy(x => x.LastName)
                .ToListAsync();
        }

        public async Task AddAsync(UserAccount userAccount)
        {
            _context.UserAccounts.Add(userAccount);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(UserAccount userAccount)
        {
            _context.UserAccounts.Update(userAccount);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _context.UserAccounts.FindAsync(id);

            if (user != null)
            {
                _context.UserAccounts.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.UserAccounts.AnyAsync(x => x.Email == email);
        }
    }
}
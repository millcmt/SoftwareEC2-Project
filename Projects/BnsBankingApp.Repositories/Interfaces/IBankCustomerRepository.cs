using BnsBankingApp.Models;

namespace BnsBankingApp.Repositories.Interfaces
{
    public interface IBankCustomerRepository
    {
        Task AddAsync(BankCustomer customer);
        Task<BankCustomer?> GetByUserIdAsync(string userId);
        Task<BankCustomer?> GetByIdAsync(int id);
        Task<List<BankCustomer>> GetAllAsync();
        Task<int> CountAsync();
        Task SaveChangesAsync();
    }
}
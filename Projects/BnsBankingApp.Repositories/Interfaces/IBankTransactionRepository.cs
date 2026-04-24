using BnsBankingApp.Models;

namespace BnsBankingApp.Repositories.Interfaces
{
    public interface IBankTransactionRepository
    {
        Task AddAsync(BankTransaction transaction);
        Task<List<BankTransaction>> GetByCustomerIdAsync(int customerId);
        Task SaveChangesAsync();
    }
}
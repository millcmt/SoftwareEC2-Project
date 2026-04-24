using BnsBankingApp.Models;

namespace BnsBankingApp.Repositories.Interfaces
{
    public interface IBankCardRepository
    {
        Task AddAsync(BankCard card);
        Task<BankCard?> GetByCardNumberAsync(string cardNumber);
        Task SaveChangesAsync();
    }
}
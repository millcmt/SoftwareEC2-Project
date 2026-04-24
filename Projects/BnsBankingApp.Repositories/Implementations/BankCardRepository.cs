using BnsBankingApp.Models;
using BnsBankingApp.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BnsBankingApp.Repositories.Implementations
{
    public class BankCardRepository : IBankCardRepository
    {
        private readonly ApplicationDbContext _context;

        public BankCardRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(BankCard card)
        {
            await _context.BankCards.AddAsync(card);
        }

        public async Task<BankCard?> GetByCardNumberAsync(string cardNumber)
        {
            return await _context.BankCards.FirstOrDefaultAsync(x => x.CardNumber == cardNumber);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
using BnsBankingApp.Repositories;
using BnsBankingApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BnsBankingApp.Services.Implementations
{
    public class BankNumberService : IBankNumberService
    {
        private readonly ApplicationDbContext _context;

        public BankNumberService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateAccountNumberAsync()
        {
            var random = new Random();
            string number;

            do
            {
                number = random.Next(1000000, 9999999).ToString();
            }
            while (await _context.BankCustomers.AnyAsync(x => x.AccountNumber == number));

            return number;
        }

        public async Task<string> GenerateBnsCardNumberAsync()
        {
            var random = new Random();
            string number;

            do
            {
                number = "4001" + random.Next(10000000, 99999999).ToString();
            }
            while (await _context.BankCards.AnyAsync(x => x.CardNumber == number));

            return number;
        }
    }
}
using BnsBankingApp.Models;
using BnsBankingApp.Repositories.Interfaces;
using BnsBankingApp.Services.Interfaces;
using BnsBankingApp.ViewModels;

namespace BnsBankingApp.Services.Implementations
{
    public class BankCustomerQueryService : IBankCustomerQueryService
    {
        private readonly IBankCustomerRepository _customerRepository;
        private readonly IBankTransactionRepository _transactionRepository;

        public BankCustomerQueryService(
            IBankCustomerRepository customerRepository,
            IBankTransactionRepository transactionRepository)
        {
            _customerRepository = customerRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<List<BankCustomer>> GetAllCustomersAsync()
        {
            return await _customerRepository.GetAllAsync();
        }

        public async Task<CustomerDetailsViewModel?> GetCustomerDetailsAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
                return null;

            var transactions = await _transactionRepository.GetByCustomerIdAsync(customer.Id);

            return new CustomerDetailsViewModel
            {
                Customer = customer,
                Cards = customer.Cards.OrderByDescending(x => x.CreatedAt).ToList(),
                RecentTransactions = transactions.Take(10).ToList()
            };
        }

        public async Task<int> GetCustomerCountAsync()
        {
            return await _customerRepository.CountAsync();
        }
    }
}
using BnsBankingApp.Models;
using BnsBankingApp.Repositories.Interfaces;
using BnsBankingApp.Services.Interfaces;
using BnsBankingApp.ViewModels;

namespace BnsBankingApp.Services.Implementations
{
    public class TransactionService : ITransactionService
    {
        private readonly IBankCustomerRepository _customerRepository;
        private readonly IBankTransactionRepository _transactionRepository;

        public TransactionService(
            IBankCustomerRepository customerRepository,
            IBankTransactionRepository transactionRepository)
        {
            _customerRepository = customerRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<DepositViewModel?> GetDepositFormAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
                return null;

            return new DepositViewModel
            {
                CustomerId = customer.Id,
                CustomerName = customer.FullName,
                AccountNumber = customer.AccountNumber
            };
        }

        public async Task<WithdrawViewModel?> GetWithdrawFormAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
                return null;

            return new WithdrawViewModel
            {
                CustomerId = customer.Id,
                CustomerName = customer.FullName,
                AccountNumber = customer.AccountNumber,
                AvailableBalance = customer.AvailableBalance
            };
        }

        public async Task<(bool Succeeded, string Message)> ProcessDepositAsync(DepositViewModel model)
        {
            var customer = await _customerRepository.GetByIdAsync(model.CustomerId);
            if (customer == null)
                return (false, "Customer account not found.");

            var balanceBefore = customer.Balance;
            var balanceAfter = balanceBefore + model.Amount;

            customer.Balance = balanceAfter;
            customer.AvailableBalance = customer.AvailableBalance + model.Amount;

            await _customerRepository.SaveChangesAsync();

            var transaction = new BankTransaction
            {
                BankCustomerId = customer.Id,
                TransactionReference = $"BNS-DEP-{DateTime.UtcNow:yyyyMMddHHmmss}",
                TransactionType = "Deposit",
                Amount = model.Amount,
                BalanceBefore = balanceBefore,
                BalanceAfter = balanceAfter,
                Description = string.IsNullOrWhiteSpace(model.Description)
                    ? "Cash deposit"
                    : model.Description
            };

            await _transactionRepository.AddAsync(transaction);
            await _transactionRepository.SaveChangesAsync();

            return (true, "Deposit processed successfully.");
        }

        public async Task<(bool Succeeded, string Message)> ProcessWithdrawalAsync(WithdrawViewModel model)
        {
            var customer = await _customerRepository.GetByIdAsync(model.CustomerId);
            if (customer == null)
                return (false, "Customer account not found.");

            if (model.Amount > customer.AvailableBalance)
                return (false, "Insufficient available balance for this withdrawal.");

            var balanceBefore = customer.Balance;
            var balanceAfter = balanceBefore - model.Amount;

            customer.Balance = balanceAfter;
            customer.AvailableBalance = customer.AvailableBalance - model.Amount;

            await _customerRepository.SaveChangesAsync();

            var transaction = new BankTransaction
            {
                BankCustomerId = customer.Id,
                TransactionReference = $"BNS-WDR-{DateTime.UtcNow:yyyyMMddHHmmss}",
                TransactionType = "Withdrawal",
                Amount = model.Amount,
                BalanceBefore = balanceBefore,
                BalanceAfter = balanceAfter,
                Description = string.IsNullOrWhiteSpace(model.Description)
                    ? "Cash withdrawal"
                    : model.Description
            };

            await _transactionRepository.AddAsync(transaction);
            await _transactionRepository.SaveChangesAsync();

            return (true, "Withdrawal processed successfully.");
        }
    }
}
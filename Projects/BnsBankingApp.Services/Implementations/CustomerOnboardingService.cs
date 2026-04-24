using BnsBankingApp.Models;
using BnsBankingApp.Repositories.Interfaces;
using BnsBankingApp.Services.Interfaces;
using BnsBankingApp.Utilities;
using BnsBankingApp.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace BnsBankingApp.Services.Implementations
{
    public class CustomerOnboardingService : ICustomerOnboardingService
    {
        private readonly IBankCustomerRepository _customerRepository;
        private readonly IBankCardRepository _cardRepository;
        private readonly IBankTransactionRepository _transactionRepository;
        private readonly IBankNumberService _bankNumberService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CustomerOnboardingService(
            IBankCustomerRepository customerRepository,
            IBankCardRepository cardRepository,
            IBankTransactionRepository transactionRepository,
            IBankNumberService bankNumberService,
            UserManager<ApplicationUser> userManager)
        {
            _customerRepository = customerRepository;
            _cardRepository = cardRepository;
            _transactionRepository = transactionRepository;
            _bankNumberService = bankNumberService;
            _userManager = userManager;
        }

        public async Task<(bool Succeeded, string Message, string TempPassword)> CreateCustomerAsync(CreateCustomerViewModel model)
        {
            if (model.OpeningBalance < 10000)
            {
                return (false, "Opening balance must be at least J$10,000.", string.Empty);
            }

            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                return (false, "A user with this email already exists.", string.Empty);
            }

            var tempPassword = PasswordGenerator.GenerateTemporaryPassword();

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                FullName = model.FullName,
                AddressLine = model.Address,
                EmailConfirmed = true,
                MustChangePassword = true,
                IsActive = true
            };

            var createResult = await _userManager.CreateAsync(user, tempPassword);
            if (!createResult.Succeeded)
            {
                return (false, string.Join(" | ", createResult.Errors.Select(x => x.Description)), string.Empty);
            }

            await _userManager.AddToRoleAsync(user, RoleNames.Customer);

            var accountNumber = await _bankNumberService.GenerateAccountNumberAsync();
            var cardNumber = await _bankNumberService.GenerateBnsCardNumberAsync();

            var customer = new BankCustomer
            {
                UserId = user.Id,
                FullName = model.FullName,
                Address = model.Address,
                AccountNumber = accountNumber,
                AccountType = model.AccountType,
                Balance = model.OpeningBalance,
                AvailableBalance = model.OpeningBalance
            };

            await _customerRepository.AddAsync(customer);
            await _customerRepository.SaveChangesAsync();

            var card = new BankCard
            {
                BankCustomerId = customer.Id,
                CardNumber = cardNumber,
                LastFourDigits = cardNumber[^4..],
                ExpiryMonthYear = "12/30",
                IsActive = true
            };

            await _cardRepository.AddAsync(card);
            await _cardRepository.SaveChangesAsync();

            await _transactionRepository.AddAsync(new BankTransaction
            {
                BankCustomerId = customer.Id,
                TransactionReference = $"BNS-OPEN-{DateTime.UtcNow:yyyyMMddHHmmss}",
                TransactionType = "Deposit",
                Amount = model.OpeningBalance,
                BalanceBefore = 0,
                BalanceAfter = model.OpeningBalance,
                Description = "Opening account balance"
            });

            await _transactionRepository.SaveChangesAsync();

            return (true, "Customer created successfully.", tempPassword);
        }
    }
}
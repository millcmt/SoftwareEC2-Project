using BnsBankingApp.Repositories.Interfaces;
using BnsBankingApp.Services.Interfaces;
using BnsBankingApp.Utilities;
using BnsBankingApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BnsBankingApp.Web.Controllers
{
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Teller}")]
    public class TransactionsController : Controller
    {
        private readonly ITransactionService _transactionService;
        private readonly IBankCustomerRepository _customerRepository;
        private readonly IBankTransactionRepository _transactionRepository;

        public TransactionsController(
            ITransactionService transactionService,
            IBankCustomerRepository customerRepository,
            IBankTransactionRepository transactionRepository)
        {
            _transactionService = transactionService;
            _customerRepository = customerRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<IActionResult> Index(string? searchTerm)
        {
            ViewData["Title"] = "Transactions";

            var customers = await _customerRepository.GetAllAsync();
            var transactionItems = new List<TransactionListItemViewModel>();

            foreach (var customer in customers)
            {
                var customerTransactions = await _transactionRepository.GetByCustomerIdAsync(customer.Id);

                transactionItems.AddRange(customerTransactions.Select(txn => new TransactionListItemViewModel
                {
                    CustomerId = customer.Id,
                    CustomerName = customer.FullName,
                    AccountNumber = customer.AccountNumber,
                    TransactionReference = txn.TransactionReference,
                    TransactionType = txn.TransactionType,
                    Amount = txn.Amount,
                    BalanceBefore = txn.BalanceBefore,
                    BalanceAfter = txn.BalanceAfter,
                    Description = txn.Description,
                    CreatedAt = txn.CreatedAt
                }));
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();

                transactionItems = transactionItems
                    .Where(x =>
                        x.CustomerName.ToLower().Contains(term) ||
                        x.AccountNumber.ToLower().Contains(term))
                    .ToList();
            }

            var model = new TransactionsIndexViewModel
            {
                SearchTerm = searchTerm,
                Transactions = transactionItems
                    .OrderByDescending(x => x.CreatedAt)
                    .ToList()
            };

            return View(model);
        }

        public async Task<IActionResult> Deposit(int customerId)
        {
            ViewData["Title"] = "Deposit";
            var model = await _transactionService.GetDepositFormAsync(customerId);

            if (model == null)
                return NotFound();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deposit(DepositViewModel model)
        {
            ViewData["Title"] = "Deposit";

            if (!ModelState.IsValid)
                return View(model);

            var result = await _transactionService.ProcessDepositAsync(model);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(History), new { customerId = model.CustomerId });
        }

        public async Task<IActionResult> Withdraw(int customerId)
        {
            ViewData["Title"] = "Withdraw";
            var model = await _transactionService.GetWithdrawFormAsync(customerId);

            if (model == null)
                return NotFound();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Withdraw(WithdrawViewModel model)
        {
            ViewData["Title"] = "Withdraw";

            if (!ModelState.IsValid)
                return View(model);

            var result = await _transactionService.ProcessWithdrawalAsync(model);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Message);

                var refreshed = await _transactionService.GetWithdrawFormAsync(model.CustomerId);
                if (refreshed != null)
                {
                    model.CustomerName = refreshed.CustomerName;
                    model.AccountNumber = refreshed.AccountNumber;
                    model.AvailableBalance = refreshed.AvailableBalance;
                }

                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(History), new { customerId = model.CustomerId });
        }

        public async Task<IActionResult> History(int customerId)
        {
            ViewData["Title"] = "Transaction History";

            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
                return NotFound();

            var transactions = await _transactionRepository.GetByCustomerIdAsync(customerId);

            ViewBag.CustomerName = customer.FullName;
            ViewBag.AccountNumber = customer.AccountNumber;
            ViewBag.CustomerId = customer.Id;
            ViewBag.AvailableBalance = customer.AvailableBalance;

            return View(transactions);
        }
    }
}
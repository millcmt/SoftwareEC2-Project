using BnsBankingApp.Services.Interfaces;
using BnsBankingApp.Utilities;
using BnsBankingApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BnsBankingApp.Web.Controllers
{
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Teller}")]
    public class CustomersController : Controller
    {
        private readonly ICustomerOnboardingService _customerOnboardingService;
        private readonly IBankCustomerQueryService _bankCustomerQueryService;

        public CustomersController(
            ICustomerOnboardingService customerOnboardingService,
            IBankCustomerQueryService bankCustomerQueryService)
        {
            _customerOnboardingService = customerOnboardingService;
            _bankCustomerQueryService = bankCustomerQueryService;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Customers";
            var customers = await _bankCustomerQueryService.GetAllCustomersAsync();
            return View(customers);
        }

        public IActionResult Create()
        {
            ViewData["Title"] = "Create Customer";
            return View(new CreateCustomerViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCustomerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _customerOnboardingService.CreateCustomerAsync(model);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }

            TempData["SuccessMessage"] = $"Customer created successfully. Temporary password: {result.TempPassword}";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            ViewData["Title"] = "Customer Details";
            var model = await _bankCustomerQueryService.GetCustomerDetailsAsync(id);

            if (model == null)
                return NotFound();

            return View(model);
        }
    }
}
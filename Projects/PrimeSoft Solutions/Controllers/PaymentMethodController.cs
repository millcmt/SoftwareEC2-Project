using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrimeSoftSolutions.Services;
using PrimeSoftSolutions.Services.Interfaces;
using PrimeSoftSolutions.ViewModels;
using System.Security.Claims;

namespace PrimeSoftSolutions.Controllers
{
    [Authorize(Roles = "Customer")]
    public class PaymentMethodController : Controller
    {
        private readonly IPaymentMethodService _paymentMethodService;
        private readonly IPaymentValidationService _paymentValidationService;

        public PaymentMethodController(
            IPaymentMethodService paymentMethodService,
            IPaymentValidationService paymentValidationService)
        {
            _paymentMethodService = paymentMethodService;
            _paymentValidationService = paymentValidationService;
        }

        private int GetUserId()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userIdValue))
                throw new UnauthorizedAccessException("User ID claim not found.");

            return int.Parse(userIdValue);
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            var methods = await _paymentMethodService.GetCustomerPaymentMethodsAsync(userId);
            return View(methods);
        }

        public IActionResult Create()
        {
            return View(new PaymentMethodViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PaymentMethodViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var validationResult = _paymentValidationService.ValidatePaymentDetails(model);

            if (!validationResult.IsValid || !validationResult.IsApproved)
            {
                ModelState.AddModelError(string.Empty, validationResult.Message);
                return View(model);
            }

            model.Provider = validationResult.Provider;

            var userId = GetUserId();
            await _paymentMethodService.AddPaymentMethodAsync(userId, model);

            TempData["SuccessMessage"] = "Payment method validated and saved successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var userId = GetUserId();
            var method = await _paymentMethodService.GetPaymentMethodByIdAsync(id, userId);

            if (method == null)
                return NotFound();

            var model = new PaymentMethodViewModel
            {
                Id = method.Id,
                PaymentType = method.PaymentType,
                Provider = method.Provider,
                CardHolderName = method.CardHolderName,
                ExpiryMonth = int.Parse(method.ExpiryMonthYear.Substring(0, 2)),
                ExpiryYear = 2000 + int.Parse(method.ExpiryMonthYear.Substring(3, 2)),
                BillingEmail = method.BillingEmail,
                BillingPhoneNumber = method.BillingPhoneNumber,
                IsDefault = method.IsDefault
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PaymentMethodViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var validationResult = _paymentValidationService.ValidatePaymentDetails(model);

            if (!validationResult.IsValid || !validationResult.IsApproved)
            {
                ModelState.AddModelError(string.Empty, validationResult.Message);
                return View(model);
            }

            model.Provider = validationResult.Provider;

            var userId = GetUserId();
            await _paymentMethodService.UpdatePaymentMethodAsync(userId, model);

            TempData["SuccessMessage"] = "Payment method updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            await _paymentMethodService.DeletePaymentMethodAsync(id, userId);

            TempData["SuccessMessage"] = "Payment method removed successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetDefault(int id)
        {
            var userId = GetUserId();
            await _paymentMethodService.SetDefaultPaymentMethodAsync(id, userId);

            TempData["SuccessMessage"] = "Default payment method updated.";
            return RedirectToAction(nameof(Index));
        }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrimeSoftSolutions.Services.Interfaces;
using PrimeSoftSolutions.ViewModels;
using System.Security.Claims;

namespace PrimeSoftSolutions.Controllers
{
    [Authorize(Roles = "Customer")]
    public class ShippingAddressController : Controller
    {
        private readonly IShippingAddressService _shippingAddressService;

        public ShippingAddressController(IShippingAddressService shippingAddressService)
        {
            _shippingAddressService = shippingAddressService;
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
            var addresses = await _shippingAddressService.GetCustomerAddressesAsync(userId);
            return View(addresses);
        }

        public IActionResult Create()
        {
            return View(new ShippingAddressViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ShippingAddressViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = GetUserId();
            await _shippingAddressService.AddAddressAsync(userId, model);

            TempData["SuccessMessage"] = "Shipping address added successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var userId = GetUserId();
            var address = await _shippingAddressService.GetAddressByIdAsync(id, userId);

            if (address == null)
                return NotFound();

            var model = new ShippingAddressViewModel
            {
                Id = address.Id,
                FullName = address.FullName,
                PhoneNumber = address.PhoneNumber,
                StreetAddress = address.StreetAddress,
                AddressLine2 = address.AddressLine2,
                City = address.City,
                Parish = address.Parish,
                PostalCode = address.PostalCode,
                Country = address.Country,
                IsDefault = address.IsDefault
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ShippingAddressViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = GetUserId();
            await _shippingAddressService.UpdateAddressAsync(userId, model);

            TempData["SuccessMessage"] = "Shipping address updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            await _shippingAddressService.DeleteAddressAsync(id, userId);

            TempData["SuccessMessage"] = "Shipping address removed successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetDefault(int id)
        {
            var userId = GetUserId();
            await _shippingAddressService.SetDefaultAddressAsync(id, userId);

            TempData["SuccessMessage"] = "Default shipping address updated.";
            return RedirectToAction(nameof(Index));
        }
    }
}
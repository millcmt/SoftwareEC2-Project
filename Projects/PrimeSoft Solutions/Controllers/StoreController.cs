using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrimeSoftSolutions.Services.Interfaces;
using System.Security.Claims;

namespace PrimeSoftSolutions.Controllers
{
    [Authorize(Roles = "Customer")]
    public class StoreController : Controller
    {
        private readonly ISoftwarePackageService _service;
        private readonly ICartService _cartService;

        public StoreController(ISoftwarePackageService service, ICartService cartService)
        {
            _service = service;
            _cartService = cartService;
        }

        private async Task LoadCartCountAsync()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrWhiteSpace(userIdValue))
            {
                var userId = int.Parse(userIdValue);
                var cartItems = await _cartService.GetCartItemsAsync(userId);
                ViewBag.CartCount = cartItems.Sum(x => x.Quantity);
            }
            else
            {
                ViewBag.CartCount = 0;
            }
        }

        public async Task<IActionResult> Index(string? search)
        {
            ViewData["Title"] = "Available Software";
            ViewData["Search"] = search;

            await LoadCartCountAsync();

            var packages = await _service.GetAllAsync(search);
            return View(packages);
        }

        public async Task<IActionResult> Details(int id)
        {
            await LoadCartCountAsync();

            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();

            return View(item);
        }
    }
}
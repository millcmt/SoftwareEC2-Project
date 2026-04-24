using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrimeSoftSolutions.Services.Interfaces;
using PrimeSoftSolutions.ViewModels;
using System.Security.Claims;

namespace PrimeSoftSolutions.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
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

            var viewModel = new CartPageViewModel
            {
                CartItems = await _cartService.GetCartItemsAsync(userId),
                SavedItems = await _cartService.GetSavedItemsAsync(userId)
            };

            ViewBag.CartCount = viewModel.TotalItems;

            ViewData["Title"] = "My Cart";
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int packageId)
        {
            var userId = GetUserId();

            await _cartService.AddToCartAsync(userId, packageId, 1);
            return RedirectToAction("Index", "Store");
        }

        public async Task<IActionResult> Increase(int id)
        {
            await _cartService.IncreaseQuantityAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Decrease(int id)
        {
            await _cartService.DecreaseQuantityAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Remove(int id)
        {
            await _cartService.RemoveAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> SaveForLater(int id)
        {
            await _cartService.SaveForLaterAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> MoveToCart(int id)
        {
            await _cartService.MoveToCartAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrimeSoftSolutions.Services.Interfaces;
using PrimeSoftSolutions.ViewModels;
using System.Security.Claims;

namespace PrimeSoftSolutions.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CheckoutController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IShippingAddressService _shippingAddressService;
        private readonly IPaymentMethodService _paymentMethodService;
        private readonly IOrderService _orderService;

        public CheckoutController(
            ICartService cartService,
            IShippingAddressService shippingAddressService,
            IPaymentMethodService paymentMethodService,
            IOrderService orderService)
        {
            _cartService = cartService;
            _shippingAddressService = shippingAddressService;
            _paymentMethodService = paymentMethodService;
            _orderService = orderService;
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

            var cartItems = await _cartService.GetCartItemsAsync(userId);

            if (cartItems == null || !cartItems.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            var checkoutItems = cartItems.Select(item => new CheckoutItemViewModel
            {
                SoftwarePackageId = item.SoftwarePackageId,
                SoftwareName = $"{item.SoftwarePackage?.Brand} {item.SoftwarePackage?.Model}".Trim(),
                Quantity = item.Quantity,
                UnitPrice = item.SoftwarePackage?.Price ?? 0
            }).ToList();

            var addresses = await _shippingAddressService.GetCustomerAddressesAsync(userId);
            var paymentMethods = await _paymentMethodService.GetCustomerPaymentMethodsAsync(userId);

            var defaultAddress = addresses.FirstOrDefault(a => a.IsDefault);
            var defaultPayment = paymentMethods.FirstOrDefault(p => p.IsDefault);

            var model = new CheckoutViewModel
            {
                CartItems = checkoutItems,
                ShippingAddresses = addresses,
                PaymentMethods = paymentMethods,
                SelectedShippingAddressId = defaultAddress?.Id ?? 0,
                SelectedPaymentMethodId = defaultPayment?.Id ?? 0,
                Subtotal = checkoutItems.Sum(x => x.LineTotal),
                TotalAmount = checkoutItems.Sum(x => x.LineTotal)
            };

            ViewData["Title"] = "Checkout";
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmOrder(CheckoutViewModel model)
        {
            var userId = GetUserId();

            var cartItems = await _cartService.GetCartItemsAsync(userId);

            if (cartItems == null || !cartItems.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            var checkoutItems = cartItems.Select(item => new CheckoutItemViewModel
            {
                SoftwarePackageId = item.SoftwarePackageId,
                SoftwareName = $"{item.SoftwarePackage?.Brand} {item.SoftwarePackage?.Model}".Trim(),
                Quantity = item.Quantity,
                UnitPrice = item.SoftwarePackage?.Price ?? 0
            }).ToList();

            var addresses = await _shippingAddressService.GetCustomerAddressesAsync(userId);
            var paymentMethods = await _paymentMethodService.GetCustomerPaymentMethodsAsync(userId);

            model.CartItems = checkoutItems;
            model.ShippingAddresses = addresses;
            model.PaymentMethods = paymentMethods;
            model.Subtotal = checkoutItems.Sum(x => x.LineTotal);
            model.TotalAmount = checkoutItems.Sum(x => x.LineTotal);

            if (!ModelState.IsValid)
                return View("Index", model);

            int orderId = await _orderService.CreateOrderAsync(userId, model);

            await _cartService.ClearCartAsync(userId);

            TempData["SuccessMessage"] = "Order placed successfully.";
            return RedirectToAction(nameof(Success), new { id = orderId });
        }

        public async Task<IActionResult> Success(int id)
        {
            var userId = GetUserId();

            var order = await _orderService.GetOrderByIdAsync(id, userId);
            if (order == null)
                return NotFound();

            return View(order);
        }
    }
}
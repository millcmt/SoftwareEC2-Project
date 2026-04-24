using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrimeSoftSolutions.Services.Interfaces;
using System.Security.Claims;

namespace PrimeSoftSolutions.Controllers
{
    [Authorize(Roles = "Customer")]
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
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
            var orders = await _orderService.GetCustomerOrdersAsync(userId);

            ViewData["Title"] = "My Orders";
            return View(orders);
        }

        public async Task<IActionResult> Details(int id)
        {
            var userId = GetUserId();
            var model = await _orderService.GetOrderDetailsAsync(id, userId);

            if (model == null)
                return NotFound();

            ViewData["Title"] = "Order Details";
            return View(model);
        }
    }
}
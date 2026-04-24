using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PrimeSoftSolutions.Controllers
{
    public class HomeController : Controller
    {
        // Public landing page
        public IActionResult Index()
        {
            ViewData["Title"] = "Welcome";
            return View();
        }

        // Admin-only dashboard
        [Authorize(Roles = "Admin")]
        public IActionResult AdminDashboard()
        {
            ViewData["Title"] = "Dashboard";
            return View();
        }

        // Customer-only dashboard
        [Authorize(Roles = "Customer")]
        public IActionResult CustomerDashboard()
        {
            ViewData["Title"] = "Customer Dashboard";
            return View();
        }

        public IActionResult About()
        {
            ViewData["Title"] = "About Us";
            return View();
        }

        public IActionResult Privacy()
        {
            ViewData["Title"] = "Privacy";
            return View();
        }
    }
}
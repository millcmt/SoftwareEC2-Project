using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using PrimeSoftSolutions.Services.Interfaces;
using PrimeSoftSolutions.ViewModels;
using System.Security.Claims;

namespace PrimeSoftSolutions.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserAccountService _service;

        public AccountController(IUserAccountService service)
        {
            _service = service;
        }

        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var user = await _service.AuthenticateAsync(viewModel.Email, viewModel.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(viewModel);
            }

            var claims = new List<Claim>
{
    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
    new Claim(ClaimTypes.Name, user.Email),
    new Claim(ClaimTypes.Role, user.Role),
    new Claim("FullName", $"{user.FirstName} {user.LastName}")
};

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            if (user.Role == "Admin")
                return RedirectToAction("AdminDashboard", "Home");

            return RedirectToAction("CustomerDashboard", "Home");
        }

        public IActionResult Register()
        {
            return View(new RegisterCustomerViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterCustomerViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var success = await _service.RegisterCustomerAsync(viewModel);

            if (!success)
            {
                ModelState.AddModelError("", "Email already exists.");
                return View(viewModel);
            }

            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
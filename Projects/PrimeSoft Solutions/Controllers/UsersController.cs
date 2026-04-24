using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrimeSoftSolutions.Services.Interfaces;
using PrimeSoftSolutions.ViewModels;

namespace PrimeSoftSolutions.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly IUserAccountService _service;

        public UsersController(IUserAccountService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(string? role)
        {
            ViewData["RoleFilter"] = role;
            var users = await _service.GetAllAsync(role);
            return View(users);
        }

        public IActionResult Create()
        {
            ViewData["Roles"] = new List<string> { "Admin", "Customer" };
            return View(new RegisterCustomerViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegisterCustomerViewModel viewModel, string role)
        {
            ViewData["Roles"] = new List<string> { "Admin", "Customer" };

            if (!ModelState.IsValid)
                return View(viewModel);

            var success = await _service.AdminCreateUserAsync(viewModel, role);

            if (!success)
            {
                ModelState.AddModelError("", "Email already exists.");
                return View(viewModel);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> EditRole(int id)
        {
            var user = await _service.GetByIdAsync(id);
            if (user == null) return NotFound();

            ViewData["Roles"] = new List<string> { "Admin", "Customer" };

            var viewModel = new UserRoleUpdateViewModel
            {
                Id = user.Id,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                Role = user.Role
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRole(UserRoleUpdateViewModel viewModel)
        {
            ViewData["Roles"] = new List<string> { "Admin", "Customer" };

            if (!ModelState.IsValid)
                return View(viewModel);

            await _service.UpdateRoleAsync(viewModel.Id, viewModel.Role);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var user = await _service.GetByIdAsync(id);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
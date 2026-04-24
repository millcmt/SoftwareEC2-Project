using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrimeSoftSolutions.Models;
using PrimeSoftSolutions.Services.Interfaces;
using PrimeSoftSolutions.Utilities;
using PrimeSoftSolutions.ViewModels;

namespace PrimeSoftSolutions.Controllers
{
    /// <summary>
    /// Handles all software package actions.
    /// It connects the Views to the Service layer.
    /// </summary>
    /// 
    [Authorize(Roles = "Admin")]
    public class SoftwarePackagesController : Controller
    {
        // Service layer connection
        private readonly ISoftwarePackageService _service;

        public SoftwarePackagesController(ISoftwarePackageService service)
        {
            _service = service;
        }

        /// <summary>
        /// Displays all software packages.
        /// Also supports search by Brand or Model.
        /// </summary>
        public async Task<IActionResult> Index(string? search)
        {
            ViewData["Title"] = "Software Packages";
            ViewData["Search"] = search;

            var data = await _service.GetAllAsync(search);
            return View(data);
        }

        /// <summary>
        /// Displays details for one software package.
        /// </summary>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var item = await _service.GetByIdAsync(id.Value);
            if (item == null) return NotFound();

            return View(item);
        }

        /// <summary>
        /// Displays the Create form.
        /// Uses a ViewModel instead of the main model.
        /// </summary>
        public IActionResult Create()
        {
            return View(new SoftwarePackageViewModel());
        }

        /// <summary>
        /// Saves a new software package.
        /// Image path is cleaned before saving.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SoftwarePackageViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var softwarePackage = new SoftwarePackage
            {
                Brand = viewModel.Brand,
                Model = viewModel.Model,
                ManufactureDate = viewModel.ManufactureDate,
                Quantity = viewModel.Quantity,
                Price = viewModel.Price,
                Image = ImagePathHelper.Normalize(viewModel.Image)
            };

            await _service.CreateAsync(softwarePackage);
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Displays the Edit form.
        /// Loads existing data into the ViewModel.
        /// </summary>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var item = await _service.GetByIdAsync(id.Value);
            if (item == null) return NotFound();

            var viewModel = new SoftwarePackageViewModel
            {
                Id = item.Id,
                Brand = item.Brand,
                Model = item.Model,
                ManufactureDate = item.ManufactureDate,
                Quantity = item.Quantity,
                Price = item.Price,
                Image = item.Image
            };

            return View(viewModel);
        }

        /// <summary>
        /// Updates an existing software package.
        /// Image path is cleaned before saving.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SoftwarePackageViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();
            if (!ModelState.IsValid) return View(viewModel);

            var softwarePackage = new SoftwarePackage
            {
                Id = viewModel.Id,
                Brand = viewModel.Brand,
                Model = viewModel.Model,
                ManufactureDate = viewModel.ManufactureDate,
                Quantity = viewModel.Quantity,
                Price = viewModel.Price,
                Image = ImagePathHelper.Normalize(viewModel.Image)
            };

            await _service.UpdateAsync(softwarePackage);
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Displays the Delete confirmation page.
        /// </summary>
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var item = await _service.GetByIdAsync(id.Value);
            if (item == null) return NotFound();

            return View(item);
        }

        /// <summary>
        /// Deletes the selected software package.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
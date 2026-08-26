using Microsoft.AspNetCore.Mvc;
using PharmaApplication.Services;
using PharmaApplication.ViewModels;

namespace PharmaApplication.Controllers
{
    public class SupplierController : Controller
    {
        private readonly SupplierService _service;

        public SupplierController(SupplierService service)
        {
            _service = service;
        }

         // Listing all suppliers
        public async Task<IActionResult> Index()
        {
            var suppliers = await _service.GetAll();
            return View(suppliers);
        }

        // Adding suppliers

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(SupplierViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _service.AddSupplier(model);
            return RedirectToAction("Index");
        }

        // editing suppliers
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var supplier = await _service.GetById(id);

            if (supplier == null)
                return NotFound();

            return View(supplier);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(SupplierViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _service.Update(model);
            return RedirectToAction("Index");
        }

        // Deleting(soft delete) the suppliers

        public async Task<IActionResult> Delete(int id)
        {
            await _service.Delete(id);
            return RedirectToAction("Index");
        }
        // Restoring the deleted suppliers

        public async Task<IActionResult> Restore(int id)
        {
            await _service.Restore(id);
            return RedirectToAction("Index");
        }
    }
}

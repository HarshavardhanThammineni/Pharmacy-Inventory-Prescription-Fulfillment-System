using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PharmaApplication.Services;
using PharmaApplication.ViewModels;
using PharmaComponents;
using PharmaDatabase;

namespace PharmaApplication.Controllers
{
    [Authorize(Roles ="StoreKeeper")]
    public class MedicineController : Controller
    {
        private readonly MedicineService _service;

        public MedicineController(MedicineService service)
        {
            _service = service;
        }

        //  LIST
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int? pageNumber)
        {
            // Sorting params
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["CategorySortParm"] = sortOrder == "Category" ? "category_desc" : "Category";

            // Filter logic
            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }
            ViewData["CurrentFilter"] = searchString;

            var medicines = _service.GetMedicinesQuery();

            // KPI counts — computed before search/pagination so they reflect the full inventory
            ViewData["TotalMedicines"] = await medicines.CountAsync();
            ViewData["LowStockCount"] = await medicines.CountAsync(m => m.StockQuantity < 10);

            // Search logic
            if (!String.IsNullOrEmpty(searchString))
            {
                medicines = medicines.Where(s => s.Name.Contains(searchString)
                || s.Description.Contains(searchString) ||
                s.CategoryName.Contains(searchString));
            }

            // Sorting logic
            switch (sortOrder)
            {
                case "name_desc": medicines = medicines.OrderByDescending(s => s.Name); break;
                case "Category": medicines = medicines.OrderBy(s => s.CategoryName); break;
                case "category_desc": medicines = medicines.OrderByDescending(s => s.CategoryName); break;
                default: medicines = medicines.OrderBy(s => s.Name); break;
            }

            int pageSize = 7;
            return View(await PaginatedList<MedicineViewModel>.CreateAsync(medicines.AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        //  CREATE PAGE
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _service.GetActiveCategoriesAsync();

            ViewBag.Categories = new SelectList(categories, "CategoryId", "Name");
            ViewBag.Suppliers = new SelectList(await _service.GetAllSuppliersAsync(),
                "SupplierId",
                "SupplierName"
                );

            return View();
        }

        //  CREATE POST
        [HttpPost]
        public async Task<IActionResult> Create(MedicineViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _service.GetActiveCategoriesAsync();
                ViewBag.Categories = new SelectList(categories, "CategoryId", "Name");

                return View(model);
            }

            await _service.AddMedicine(model);

            return RedirectToAction("Index");
        }

        //  EDIT PAGE
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var medicine = await _service.GetById(id);

            if (medicine == null)
                return NotFound();

            var categories = await _service.GetActiveCategoriesAsync();

            ViewBag.Categories = new SelectList(
                categories,
                "CategoryId",
                "Name",
                medicine.CategoryId
            );

            ViewBag.Suppliers = new SelectList(await _service.GetAllSuppliersAsync(),
                "SupplierId",
                "SupplierName",
                medicine.SupplierId
                );

            return View(medicine);
        }

        //  EDIT POST
        [HttpPost]
        public async Task<IActionResult> Edit(int id, MedicineViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _service.GetActiveCategoriesAsync();
                ViewBag.Categories = new SelectList(categories, "CategoryId", "Name");

                return View(model);
            }

            await _service.UpdateMedicine(id, model);

            return RedirectToAction("Index");
        }

        //  DELETE
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteMedicine(id);
            return RedirectToAction("Index");
        }

        // Restore
        public async Task<IActionResult> Restore(int id)
        {
            await _service.RestoreMedicine(id);
            return RedirectToAction("Index");
        }

        // RESTOCK
        [HttpGet]
        public async Task<IActionResult> Restock(int id)
        {
            var medicine = await _service.GetById(id);
            return View(medicine);
        }

        [HttpPost]
        public async Task<IActionResult> Restock(int id, int quantity)
        {
            await _service.RestockMedicine(id, quantity);
            return RedirectToAction("Index");
        }

    }
}

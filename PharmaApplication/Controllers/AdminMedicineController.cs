using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaApplication.ViewModels;
using PharmaComponents;

namespace PharmaApplication.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminMedicineController : Controller
    {
        private readonly MedicineService _service;

        public AdminMedicineController(MedicineService service)
        {
            _service = service;
        }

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
    }
}
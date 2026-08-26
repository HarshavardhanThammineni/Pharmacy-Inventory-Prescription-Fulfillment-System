using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaApplication.ViewModels;
using PharmaComponents;

namespace PharmaApplication.Controllers
{
    public class CategoryController : Controller
    {
        private readonly CategoryService _service;

        public CategoryController(CategoryService service)
        {
            _service = service;
        }

        // List Categories
        public async Task<IActionResult> Index(int? pageNumber)
        {
            var categories = _service.GetCategoriesQuery();

            int pageSize = 5; // 
            var paginatedList = await PaginatedList<CategoryViewModel>.CreateAsync(
                categories.AsNoTracking(),
                pageNumber ?? 1,
                pageSize
            );

            return View(paginatedList);
        }

        //Show Create Page
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        //Handle Form Submission
        [HttpPost]
        public async Task<IActionResult> Create(CategoryViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);
                await _service.AddCategory(model);
                return RedirectToAction("Index");
            }
            catch(Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        //Editing categories
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var categories = await _service.GetAllCategories();
            var category = categories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            await _service.UpdateCategory(model);
            return RedirectToAction("Index");

        }

        //Deleting a category
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteCategoryAsync(id);
            return RedirectToAction("Index");
        }

        // Restoring a deleted item
        public async Task<IActionResult> Restore(int id)
        {
            await _service.RestoreCategoryAsync(id);
            return RedirectToAction("Index");
        }

        //Toggle Active/Inactive
        //public async Task<IActionResult> ToggleStatus(int id)
        // {
        //     await _service.ToggleCategoryStatus(id);
        //     return RedirectToAction("Index");
        // }


    }
}

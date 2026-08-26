using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Humanizer;
using Microsoft.DotNet.Scaffolding.Shared.Project;
using Microsoft.EntityFrameworkCore;
using PharmaApplication.ViewModels;
using PharmaComponents.Models;
using PharmaDatabase;


namespace PharmaComponents
{
    public class CategoryService
    {

        private readonly PharmaAppDbContext _context;
        public CategoryService(PharmaAppDbContext context)
        {
            _context = context;
        }

        // Adding a category with name checking

        public async Task AddCategory(CategoryViewModel model)
        {
            var name =model.Name.Trim();
            bool exists=await _context.Categories.AnyAsync(c => c.Name.ToLower() == name.ToLower());
            if (exists)
            {
                throw new Exception("Category Already Exists");
            }
            var category = new Category
            {
                Name = name,
                Description=model.Description,
                IsActive = model.IsActive
            };
           await _context.Categories.AddAsync(category); 
           await _context.SaveChangesAsync(); 
        }

        // Listing all categories
        public async Task<List<CategoryViewModel>> GetAllCategories()
        {
            return await _context.Categories.
                Select(m=>new CategoryViewModel
                {
                    CategoryId = m.CategoryId,
                    Name=m.Name,
                    Description=m.Description,
                    IsActive=m.IsActive
                }).ToListAsync();
        }

        // Editing the Categories
        public async Task UpdateCategory(CategoryViewModel model)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == model.CategoryId);
            if (category == null)
            {
                throw new Exception("Category not found");
            }

            category.Name = model.Name.Trim();
            category.Description = model.Description;
            category.IsActive= model.IsActive;

            await _context.SaveChangesAsync();
        }

        // Deleting a category
        public async Task DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
                throw new Exception("Category not found");

            category.IsActive = false; // Soft delete

            await _context.SaveChangesAsync();
        }

        // restoring a deleted item
        public async Task RestoreCategoryAsync(int id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
                throw new Exception("Category not found");

            category.IsActive = true;

            await _context.SaveChangesAsync();
        }

        // Toggle Active/Inactive
        public async Task ToggleCategoryStatus(int id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id);
            if (category == null)
            {
                throw new Exception("Category not found");
            }


            category.IsActive = !category.IsActive;
            await _context.SaveChangesAsync();

        }

        // Add this to CategoryService.cs
        public IQueryable<CategoryViewModel> GetCategoriesQuery()
        {
            return _context.Categories
                .Select(m => new CategoryViewModel
                {
                    CategoryId = m.CategoryId,
                    Name = m.Name,
                    Description = m.Description,
                    IsActive = m.IsActive
                });
        }
    }
}

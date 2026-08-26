using Microsoft.EntityFrameworkCore;
using PharmaApplication.ViewModels;
using PharmaComponents.Models;
using PharmaDatabase;

namespace PharmaComponents
{
    public class MedicineService
    {
        private readonly PharmaAppDbContext _context;

        public MedicineService(PharmaAppDbContext context)
        {
            _context = context;
        }

        // 🔹 ADD MEDICINE
        public async Task AddMedicine(MedicineViewModel model)
        {
            // Validate dates
            if (model.ManufacturedDate >= model.ExpiryDate)
                throw new Exception("Expiry Date must be greater than manufacturing date");

            // Validate category (FK check)
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == model.CategoryId && c.IsActive);

            if (category == null)
                throw new Exception("Invalid or inactive category");

            // Convert ViewModel → Entity
            var medicine = new Medicine
            {
                Name = model.Name.Trim(),
                CategoryId = model.CategoryId,
                ManufacturedDate = model.ManufacturedDate,
                ExpiryDate = model.ExpiryDate,
                UnitPrice = model.UnitPrice,
                StockQuantity = model.StockQuantity,
                Description = model.Description,
                IsActive = model.IsActive,
                SupplierId = model.SupplierId

            };

            await _context.Medicines.AddAsync(medicine);
            await _context.SaveChangesAsync();
        }

        // 🔹 GET ALL MEDICINES
        public async Task<List<MedicineViewModel>> GetAllMedicines()
        {
            return await _context.Medicines
                .Include(m => m.Category)
                .Include(m => m.Supplier)
                .Select(m => new MedicineViewModel
                {
                    MedicineId = m.MedicineId,
                    Name = m.Name,
                    ManufacturedDate = m.ManufacturedDate,
                    ExpiryDate = m.ExpiryDate,
                    UnitPrice = m.UnitPrice,
                    StockQuantity = m.StockQuantity,
                    Description = m.Description,
                    CategoryName = m.Category.Name,
                    SupplierName = m.Supplier.SupplierName,
                    CategoryId = m.CategoryId,
                    IsActive = m.IsActive
                })
                .ToListAsync();
        }

        // 🔹 GET BY ID (for Edit)
        public async Task<MedicineViewModel?> GetById(int id)
        {
            return await _context.Medicines
                .Where(m => m.MedicineId == id)
                .Select(m => new MedicineViewModel
                {
                    MedicineId = m.MedicineId,
                    Name = m.Name,
                    CategoryId = m.CategoryId,
                    ManufacturedDate = m.ManufacturedDate,
                    ExpiryDate = m.ExpiryDate,
                    UnitPrice = m.UnitPrice,
                    StockQuantity = m.StockQuantity,
                    Description = m.Description,
                    IsActive = m.IsActive
                })
                .FirstOrDefaultAsync();
        }

        // 🔹 GET ACTIVE CATEGORIES (for dropdown)
        public async Task<List<Category>> GetActiveCategoriesAsync()
        {
            return await _context.Categories
                .Where(c => c.IsActive)
                .ToListAsync();
        }

        // 🔹 UPDATE
        public async Task UpdateMedicine(int id, MedicineViewModel model)
        {
            var medicine = await _context.Medicines
                .FirstOrDefaultAsync(m => m.MedicineId == id);

            if (medicine == null)
                throw new Exception("Medicine not found");

            if (model.ManufacturedDate >= model.ExpiryDate)
                throw new Exception("Invalid dates");

            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == model.CategoryId && c.IsActive);

            if (category == null)
                throw new Exception("Invalid category");

            // Update fields
            medicine.Name = model.Name.Trim();
            medicine.CategoryId = model.CategoryId;
            medicine.ManufacturedDate = model.ManufacturedDate;
            medicine.ExpiryDate = model.ExpiryDate;
            medicine.UnitPrice = model.UnitPrice;
            medicine.StockQuantity = model.StockQuantity;
            medicine.Description = model.Description;
            medicine.IsActive = model.IsActive;

            await _context.SaveChangesAsync();
        }

        // 🔹 DELETE (SOFT)
        public async Task DeleteMedicine(int id)
        {
            var medicine = await _context.Medicines
                .FirstOrDefaultAsync(m => m.MedicineId == id && m.IsActive);

            if (medicine == null)
                throw new Exception("Medicine not found");

            medicine.IsActive = false;

            await _context.SaveChangesAsync();
        }

        // Restoring deleted medicines

        public async Task RestoreMedicine(int id)
        {
            var medicine = await _context.Medicines.FirstOrDefaultAsync(m => m.MedicineId == id);
            if (medicine == null)
            {
                throw new Exception("Medicine Not found");
            }
            medicine.IsActive = true; // restore
            await _context.SaveChangesAsync();
        }

        // Add this to MedicineService.cs
        public IQueryable<MedicineViewModel> GetMedicinesQuery()
        {
            return _context.Medicines
                .Include(m => m.Category)
                .Select(m => new MedicineViewModel
                {
                    MedicineId = m.MedicineId,
                    Name = m.Name,
                    ManufacturedDate = m.ManufacturedDate,
                    ExpiryDate = m.ExpiryDate,
                    UnitPrice = m.UnitPrice,
                    StockQuantity = m.StockQuantity,
                    Description = m.Description,
                    CategoryName = m.Category.Name,
                    CategoryId = m.CategoryId,
                    SupplierName=m.Supplier.SupplierName,
                    SupplierId=m.SupplierId,
                    IsActive = m.IsActive
                });
        }

        public async Task<List<Supplier>> GetAllSuppliersAsync()
        {
            return await _context.Suppliers.
                Where(s => s.IsActive)
                .ToListAsync();
        }

        public async Task RestockMedicine(int id, int quantity)
        {
            var medicine = await _context.Medicines
                .FirstOrDefaultAsync(m => m.MedicineId == id);

            if (medicine == null)
                throw new Exception("Medicine not found");

            if (quantity <= 0)
                throw new Exception("Invalid quantity");

            medicine.StockQuantity += quantity;

            await _context.SaveChangesAsync();
        }

    }
}
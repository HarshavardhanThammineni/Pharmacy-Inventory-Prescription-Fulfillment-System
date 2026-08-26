using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PharmaApplication.ViewModels;
using PharmaComponents.Models;
using PharmaDatabase;

namespace PharmaApplication.Services
{
    public class SupplierService
    {
        private readonly PharmaAppDbContext _context;

        public SupplierService(PharmaAppDbContext context)
        {
            _context = context;
        }

        // Add
        public async Task AddSupplier(SupplierViewModel model)
        {
            var name = model.SupplierName.Trim().ToLower();

            bool exists = await _context.Suppliers
                .AnyAsync(s => s.SupplierName.ToLower() == name);

            if (exists)
                throw new Exception("Supplier already exists");

            var supplier = new Supplier
            {
                SupplierName = model.SupplierName.Trim(),
                AddressLine1 = model.AddressLine1,
                AddressLine2 = model.AddressLine2,
                District = model.District,
                State = model.State,
                Country = model.Country,
                Pincode = model.Pincode,
                IsActive = model.IsActive
            };

            await _context.Suppliers.AddAsync(supplier);
            await _context.SaveChangesAsync();
        }

        // Get All (include deleted if needed)
        public async Task<List<SupplierViewModel>> GetAll()
        {
            return await _context.Suppliers
                .Select(s => new SupplierViewModel
                {
                    SupplierId = s.SupplierId,
                    SupplierName = s.SupplierName,
                    AddressLine1 = s.AddressLine1,
                    AddressLine2 = s.AddressLine2,
                    District = s.District,
                    State = s.State,
                    Country = s.Country,
                    Pincode = s.Pincode,
                    IsActive = s.IsActive
                }).ToListAsync();
        }

        // Get by Id
        public async Task<SupplierViewModel?> GetById(int id)
        {
            return await _context.Suppliers
                .Where(s => s.SupplierId == id)
                .Select(s => new SupplierViewModel
                {
                    SupplierId = s.SupplierId,
                    SupplierName = s.SupplierName,
                    AddressLine1 = s.AddressLine1,
                    AddressLine2 = s.AddressLine2,
                    District = s.District,
                    State = s.State,
                    Country = s.Country,
                    Pincode = s.Pincode,
                    IsActive = s.IsActive
                }).FirstOrDefaultAsync();
        }

        // Update
        public async Task Update(SupplierViewModel model)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierId == model.SupplierId);

            if (supplier == null)
                throw new Exception("Supplier not found");

            supplier.SupplierName = model.SupplierName.Trim();
            supplier.AddressLine1 = model.AddressLine1;
            supplier.AddressLine2 = model.AddressLine2;
            supplier.District = model.District;
            supplier.State = model.State;
            supplier.Country = model.Country;
            supplier.Pincode = model.Pincode;
            supplier.IsActive=model.IsActive;

            await _context.SaveChangesAsync();
        }

        // Soft Delete
        public async Task Delete(int id)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierId == id);

            if (supplier == null)
                throw new Exception("Supplier not found");

            supplier.IsActive = false;

            await _context.SaveChangesAsync();
        }

        // Restore
        public async Task Restore(int id)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierId == id);

            if (supplier == null)
                throw new Exception("Supplier not found");

            supplier.IsActive = true;

            await _context.SaveChangesAsync();
        }
    }
}

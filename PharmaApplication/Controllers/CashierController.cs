using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaApplication.Services;
using PharmaComponents.Models;
using PharmaDatabase;

namespace PharmaApplication.Controllers
{
    [Authorize(Roles = "Cashier")]
    public class CashierController : Controller
    {
        private readonly PharmaAppDbContext _context;

        public CashierController(PharmaAppDbContext context)
        {
            _context = context;
        }

        // Show only validated prescriptions
        public async Task<IActionResult> Index()
        {
            var data = await _context.Prescriptions
                .Include(p => p.Items)
                .Where(p => p.Status == "Validated")
                .ToListAsync();

            return View(data);
        }

        // Generate Invoice + Reduce Stock AFTER payment
        public async Task<IActionResult> GenerateInvoice(int id)
        {
            var prescription = await _context.Prescriptions
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p => p.PrescriptionId == id);

            if (prescription == null)
                return NotFound();

            decimal total = 0;

            // Calculate total
            foreach (var item in prescription.Items)
            {
                var medicine = await _context.Medicines
                    .FirstOrDefaultAsync(m => m.Name.ToLower() == item.MedicineName.ToLower());

                if (medicine == null || medicine.StockQuantity < item.Quantity)
                {
                    TempData["Error"] = "Stock changed. Cannot complete.";
                    return RedirectToAction("Index");
                }

                total += medicine.UnitPrice * item.Quantity;
            }

            // ✅ Reduce stock AFTER payment
            foreach (var item in prescription.Items)
            {
                var medicine = await _context.Medicines
                    .FirstAsync(m => m.Name.ToLower() == item.MedicineName.ToLower());

                medicine.StockQuantity -= item.Quantity;
            }

            // Create invoice
            var invoice = new Invoice
            {
                PrescriptionId = id,
                TotalAmount = total,
                CreatedDate = DateTime.Now
            };

            _context.Invoices.Add(invoice);

            // Update status
            prescription.Status = "Completed";

            await _context.SaveChangesAsync();

            return RedirectToAction("InvoiceDetails", new { id = invoice.InvoiceId });
        }

        // Show invoice
        public async Task<IActionResult> InvoiceDetails(int id)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Prescription)
                .ThenInclude(p => p.Items)
                .FirstOrDefaultAsync(i => i.InvoiceId == id);

            return View(invoice);
        }

        // Show history of invoices
        public async Task<IActionResult> InvoiceHistory()
        {
            var invoices = await _context.Invoices
                .Include(i => i.Prescription)
                .OrderByDescending(i => i.CreatedDate)
                .ToListAsync();
            return View(invoices);
;       }

        
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaApplication.ViewModels;
using PharmaComponents.Models;
using PharmaDatabase;

namespace PharmaApplication.Services
{
    public class PrescriptionService : Controller
    {
        private readonly PharmaAppDbContext _context;

        public PrescriptionService(PharmaAppDbContext context)
        {
            _context = context;
        }

        public async Task CreatePrescriptionAsync(Prescription prescription)
        {
            await _context.Prescriptions.AddAsync(prescription);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Prescription>> GetDoctorPrescriptionsAsync(string doctorId)
        {
            return await _context.Prescriptions
                .Where(p => p.DoctorId == doctorId)
                .Include(p => p.Items)
                .ToListAsync();
        }

        public async Task<Prescription> GetByIdAsync(int id)
        {
            return await _context.Prescriptions
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p => p.PrescriptionId == id);
        }

        public async Task UpdateStatusAsync(int id, string status)
        {
            var prescription = await _context.Prescriptions.FindAsync(id);

            if (prescription != null)
            {
                prescription.Status = status;
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdatePrescriptionAsync(int id, PrescriptionCreateViewModel model)
        {
            var prescription = await _context.Prescriptions
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p => p.PrescriptionId == id);

            if (prescription == null)
                return;

            //  do not allow edit after sending
            if (prescription.Status == "InProcess" || prescription.Status=="Completed")
                return;

            // update basic fields
            prescription.PatientName = model.PatientName;
            prescription.Age = model.Age;
            prescription.Gender = model.Gender;

            //  remove old items
            _context.PrescriptionItems.RemoveRange(prescription.Items);

            //  add new items
            prescription.Items = model.Items.Select(i => new PrescriptionItem
            {
                MedicineName = i.MedicineName,
                Quantity = i.Quantity
            }).ToList();

            await _context.SaveChangesAsync();
        }

        // Pharmacist functions
        //  GET PRESCRIPTIONS FOR PHARMACIST
        public async Task<List<Prescription>> GetPendingPrescriptionsAsync()
        {
            return await _context.Prescriptions
                .Include(p => p.Items)
                .Where(p => p.Status == "SentToPharmacy")
                .ToListAsync();
        }

        //  APPROVE (VALIDATE + REDUCE STOCK)
        public async Task<bool> ApprovePrescriptionAsync(int id)
        {
            var prescription = await _context.Prescriptions
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p => p.PrescriptionId == id);

            if (prescription == null) return false;

            foreach (var item in prescription.Items)
            {
                var medicine = await _context.Medicines
                    .FirstOrDefaultAsync(m => m.Name.ToLower() == item.MedicineName.ToLower());

                if (medicine == null || medicine.StockQuantity < item.Quantity)
                {
                    prescription.Status = "Rejected";
                    await _context.SaveChangesAsync();
                    return false;
                }
            }

            //  ONLY validation
            prescription.Status = "Validated";
            await _context.SaveChangesAsync();

            return true;
        }



        //  REJECT
        public async Task RejectPrescriptionAsync(int id)
        {
            var prescription = await _context.Prescriptions.FindAsync(id);

            if (prescription != null)
            {
                prescription.Status = "Rejected";
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Prescription>> GetAllPharmacistPrescriptionsAsync()
        {
            return await _context.Prescriptions
                .Include(p => p.Items)
                // Show everything except the initial "Draft" or "DoctorOnly" statuses
                .Where(p => p.Status == "SentToPharmacy" || p.Status == "Validated" || p.Status == "Rejected")
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();
        }
    }
}

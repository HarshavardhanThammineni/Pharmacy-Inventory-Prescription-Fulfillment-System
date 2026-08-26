using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaApplication.Services;

namespace PharmaApplication.Controllers
{
    [Authorize(Roles = "Pharmacist")]
    public class PharmacistController : Controller
    {


        private readonly PrescriptionService _service;

        public PharmacistController(PrescriptionService service)
        {
            _service = service;
        }

        //  LIST
        public async Task<IActionResult> Index()
        {
            var data = await _service.GetAllPharmacistPrescriptionsAsync();
            return View(data);
        }

        //  VALIDATE
        public async Task<IActionResult> Approve(int id)
        {
            var success = await _service.ApprovePrescriptionAsync(id);

            if (!success)
            {
                TempData["Error"] = "Stock not available → Prescription Rejected";
                await _service.RejectPrescriptionAsync(id);
            }

            return RedirectToAction("Index");
        }

        //  REJECT
        public async Task<IActionResult> Reject(int id)
        {
            await _service.RejectPrescriptionAsync(id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            var prescription = await _service.GetByIdAsync(id); // Ensure service has this
            if (prescription == null) return NotFound();
            return View(prescription);
        }
    }
}

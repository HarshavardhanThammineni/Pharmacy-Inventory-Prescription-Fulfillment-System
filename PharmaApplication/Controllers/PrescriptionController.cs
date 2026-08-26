using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PharmaApplication.Services;
using PharmaApplication.ViewModels;
using PharmaComponents.Models;
using PharmaDatabase;

namespace PharmaApplication.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class PrescriptionController : Controller
    {
        private readonly PrescriptionService _service;
        private readonly UserManager<Users> _userManager;

        public PrescriptionController(PrescriptionService service,
                                      UserManager<Users> userManager)
        {
            _service = service;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var doctorId = _userManager.GetUserId(User);
            var data = await _service.GetDoctorPrescriptionsAsync(doctorId);
            return View(data);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(PrescriptionCreateViewModel model)
        {
            var doctorId = _userManager.GetUserId(User);

            var prescription = new Prescription
            {
                DoctorId = doctorId,
                PatientName = model.PatientName,
                Age = model.Age,
                Gender = model.Gender,
                CreatedDate = DateTime.Now,
                Status = "Created",
                Items = model.Items.Select(i => new PrescriptionItem
                {
                    MedicineName = i.MedicineName,
                    Quantity = i.Quantity
                }).ToList()
            };

            await _service.CreatePrescriptionAsync(prescription);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var prescription = await _service.GetByIdAsync(id);

            if (prescription == null)
                return NotFound();

            if (prescription.Status != "Created" && prescription.Status!= "SentToPharmacy")
                return RedirectToAction("Index");

            var model = new PrescriptionCreateViewModel
            {
                PatientName = prescription.PatientName,
                Age = prescription.Age,
                Gender = prescription.Gender,
                Items = prescription.Items.Select(i => new PrescriptionItemViewModel
                {
                    MedicineName = i.MedicineName,
                    Quantity = i.Quantity
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, PrescriptionCreateViewModel model)
        {
            await _service.UpdatePrescriptionAsync(id, model);

            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Details(int id)
        {
            var data = await _service.GetByIdAsync(id);
            return View(data);
        }

        public async Task<IActionResult> Send(int id)
        {
            await _service.UpdateStatusAsync(id, "SentToPharmacy");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Cancel(int id)
        {
            var prescription = await _service.GetByIdAsync(id);
            var currentUserId = _userManager.GetUserId(User);

            if (prescription != null && prescription.DoctorId == currentUserId)
            {
                await _service.UpdateStatusAsync(id, "Cancelled");
            }
            return RedirectToAction("Index");
        }
    }
}

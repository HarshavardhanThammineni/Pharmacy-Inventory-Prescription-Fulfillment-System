using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaComponents.Models;
using PharmaDatabase;
using System.Threading.Tasks;

namespace PharmaApplication.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<Users> _userManager;
        private readonly PharmaAppDbContext _context;

        public AdminController(UserManager<Users> userManager, PharmaAppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var activeUsersCount = await _userManager.Users.CountAsync(u => u.IsApproved && u.IsActive);
            var pendingApprovalsCount = await _userManager.Users.CountAsync(u => !u.IsApproved);
            var medicinesCount = await _context.Medicines.CountAsync();
            var categoriesCount = await _context.Categories.CountAsync();

            ViewBag.ActiveUsersCount = activeUsersCount;
            ViewBag.PendingApprovalsCount = pendingApprovalsCount;
            ViewBag.MedicinesCount = medicinesCount;
            ViewBag.CategoriesCount = categoriesCount;

            return View();
        }
    }
}

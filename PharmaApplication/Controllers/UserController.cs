using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PharmaApplication.ViewModels;
using PharmaComponents.Models;

namespace PharmaApplication.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<Users> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserController(
            UserManager<Users> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // 🔹 1. LIST APPROVED USERS (excluding Admin)
        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users
                .Where(u => u.IsApproved)
                .ToList();

            var result = new List<Users>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                // ❌ Hide Admin from list
                if (roles.Contains("Admin"))
                    continue;

                result.Add(user);
            }

            return View(result);
        }

        // 🔹 2. PENDING USERS (NEW FEATURE)
        public IActionResult PendingUsers()
        {
            var users = _userManager.Users
                .Where(u => !u.IsApproved)
                .ToList();

            return View(users);
        }

        // 🔹 3. APPROVE USER
        public async Task<IActionResult> Approve(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            // ✔ Mark approved
            user.IsApproved = true;

            await _userManager.UpdateAsync(user);

            // ✔ Assign role after approval
            if (!string.IsNullOrEmpty(user.RequestedRole))
            {
                await _userManager.AddToRoleAsync(user, user.RequestedRole);
            }

            return RedirectToAction("PendingUsers");
        }

        // 🔹 4. REJECT USER (DELETE)
        public async Task<IActionResult> Reject(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }

            return RedirectToAction("PendingUsers");
        }

        // 🔹 5. EDIT USER (ADMIN CAN MODIFY)
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            var roles = _roleManager.Roles.Select(r => r.Name).ToList();
            var userRoles = await _userManager.GetRolesAsync(user);

            var model = new UserViewModel
            {
                Name = user.FullName,
                Email = user.Email,
                RoleName = userRoles.FirstOrDefault()
            };

            ViewBag.Roles = new SelectList(roles);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(string id, UserViewModel model)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            user.FullName = model.Name;

            // ❗ Email should not change (as per your requirement)
            // So we DO NOT update Email/UserName

            await _userManager.UpdateAsync(user);

            // 🔥 Update Role
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            await _userManager.AddToRoleAsync(user, model.RoleName);

            return RedirectToAction("Index");
        }

        // 🔹 6. SOFT DELETE
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            user.IsActive = false;

            await _userManager.UpdateAsync(user);

            return RedirectToAction("Index");
        }

        // 🔹 7. RESTORE USER
        public async Task<IActionResult> Restore(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            user.IsActive = true;

            await _userManager.UpdateAsync(user);

            return RedirectToAction("Index");
        }
    }
}
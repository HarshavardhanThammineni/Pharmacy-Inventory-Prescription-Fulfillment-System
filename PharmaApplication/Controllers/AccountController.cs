using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PharmaApplication.ViewModels;
using PharmaComponents.Models;

namespace PharmaApplication.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<Users> _signInManager;
        private readonly UserManager<Users> _userManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            SignInManager<Users> signInManager,
            UserManager<Users> userManager,
            ILogger<AccountController> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        // LOGIN PAGE
        [HttpGet]
        public IActionResult Login()
        {
            return View(); // Login.cshtml+_Layout.cshtml
        }

        // LOGIN POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            //var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid login");
                return View(model);
            }

           
            if (!user.IsApproved)
            {
                ModelState.AddModelError("", "Account not approved yet");
                return View(model);
            }

            if (!user.IsActive)
            {
                ModelState.AddModelError("", "User is inactive");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                false
            );

            if (result.Succeeded)
            {
               
                
                if (User.IsInRole("Admin"))
                {
                    _logger.LogInformation("valid Admin login");
                    return RedirectToAction("Index", "Admin");
                }
                else if (User.IsInRole("Doctor"))
                {
                    _logger.LogInformation("valid  Doctor login");
                    return RedirectToAction("Index", "Prescription");
                }
                else if (User.IsInRole("Pharmacist"))
                {
                    _logger.LogInformation("valid  Pharmacist login");
                    return RedirectToAction("Index", "Pharmacist");
                }
                else if (User.IsInRole("StoreKeeper"))
                {
                    _logger.LogInformation("valid  StoreKeeper login");
                    return RedirectToAction("Index", "Medicine");
                }
                else if (User.IsInRole("Cashier"))
                {
                    _logger.LogInformation("valid  Cashier login");
                    return RedirectToAction("Index", "Cashier");
                }
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Invalid Login Attempt.");
            return View(model);
        }

        // registration of users
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = new Users
            {
                FullName = model.Name,
                Email = model.Email,
                UserName = model.Email,
                RequestedRole = model.RoleName,
                IsApproved = false, 
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        // LOGOUT
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
 }

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PharmaApplication.ViewModels;
using PharmaComponents.Models;
using PharmaApplication.Services;
using Microsoft.AspNetCore.RateLimiting;

namespace PharmaApplication.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<Users> _signInManager;
        private readonly UserManager<Users> _userManager;
        private readonly ILogger<AccountController> _logger;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public AccountController(
            SignInManager<Users> signInManager,
            UserManager<Users> userManager,
            ILogger<AccountController> logger,
            IEmailService emailService,
            IConfiguration configuration)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
            _emailService = emailService;
            _configuration = configuration;
        }


        // =========================================================
        // LOGIN
        // =========================================================

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid login");
                return View(model);
            }

            if (!user.IsApproved)
            {
                ModelState.AddModelError(
                    "",
                    "Account not approved yet"
                );

                return View(model);
            }

            if (!user.IsActive)
            {
                ModelState.AddModelError(
                    "",
                    "User is inactive"
                );

                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false
            );

            if (result.Succeeded)
            {
                // Get the roles directly from the authenticated user.
                var roles = await _userManager.GetRolesAsync(user);

                if (roles.Contains("Admin"))
                {
                    _logger.LogInformation("Valid Admin login");

                    return RedirectToAction(
                        "Index",
                        "Admin"
                    );
                }

                if (roles.Contains("Doctor"))
                {
                    _logger.LogInformation("Valid Doctor login");

                    return RedirectToAction(
                        "Index",
                        "Prescription"
                    );
                }

                if (roles.Contains("Pharmacist"))
                {
                    _logger.LogInformation("Valid Pharmacist login");

                    return RedirectToAction(
                        "Index",
                        "Pharmacist"
                    );
                }

                if (roles.Contains("StoreKeeper"))
                {
                    _logger.LogInformation("Valid StoreKeeper login");

                    return RedirectToAction(
                        "Index",
                        "Medicine"
                    );
                }

                if (roles.Contains("Cashier"))
                {
                    _logger.LogInformation("Valid Cashier login");

                    return RedirectToAction(
                        "Index",
                        "Cashier"
                    );
                }

                return RedirectToAction(
                    "Index",
                    "Home"
                );
            }

            ModelState.AddModelError(
                string.Empty,
                "Invalid Login Attempt."
            );

            return View(model);
        }


        // =========================================================
        // REGISTRATION
        // =========================================================

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null)
            {
                // Generate token
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                // Build link
                var baseUrl = _configuration["App:BaseUrl"];
                if (string.IsNullOrEmpty(baseUrl))
                {
                    _logger.LogError("App:BaseUrl is not configured in appsettings.");
                }

                var resetLink = $"{baseUrl}/Account/ResetPassword?token={Uri.EscapeDataString(token)}&email={Uri.EscapeDataString(model.Email)}";

                await _emailService.SendPasswordResetEmailAsync(user.Email, user.FullName, resetLink);
            }

            // Always redirect to confirmation to prevent enumeration
            return RedirectToAction(nameof(ForgotPasswordConfirmation));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string? token, string? email)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
            {
                ModelState.AddModelError("", "Invalid password reset token.");
            }

            return View(new ResetPasswordViewModel { Token = token ?? string.Empty, Email = email ?? string.Empty });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToAction(nameof(ResetPasswordConfirmation));
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(ResetPasswordConfirmation));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new Users
            {
                FullName = model.Name,
                Email = model.Email,
                UserName = model.Email,
                RequestedRole = model.RoleName,
                IsApproved = false,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(
                user,
                model.Password
            );

            if (result.Succeeded)
            {
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    "",
                    error.Description
                );
            }

            return View(model);
        }


        // =========================================================
        // GOOGLE LOGIN
        // =========================================================

        [HttpGet]
        public IActionResult GoogleLogin(
            string? returnUrl = null)
        {
            var redirectUrl = Url.Action(
                nameof(ExternalLoginCallback),
                "Account",
                new { returnUrl }
            );

            var properties =
                _signInManager
                    .ConfigureExternalAuthenticationProperties(
                        "Google",
                        redirectUrl
                    );

            return Challenge(
                properties,
                "Google"
            );
        }


        // =========================================================
        // EXTERNAL LOGIN CALLBACK
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> ExternalLoginCallback(
            string? returnUrl = null,
            string? remoteError = null)
        {
            if (!string.IsNullOrEmpty(remoteError))
            {
                TempData["Error"] =
                    $"Google authentication error: {remoteError}";

                return RedirectToAction(
                    nameof(Login)
                );
            }

            var info =
                await _signInManager.GetExternalLoginInfoAsync();

            if (info == null)
            {
                TempData["Error"] =
                    "Unable to retrieve Google account information.";

                return RedirectToAction(
                    nameof(Login)
                );
            }


            // -----------------------------------------------------
            // Check whether this Google account is already linked.
            // -----------------------------------------------------

            var result =
                await _signInManager.ExternalLoginSignInAsync(
                    info.LoginProvider,
                    info.ProviderKey,
                    isPersistent: false,
                    bypassTwoFactor: true
                );


            if (result.Succeeded)
            {
                // Find the linked user so we can check approval
                // and active status.
                var linkedUser =
                    await _userManager.FindByLoginAsync(
                        info.LoginProvider,
                        info.ProviderKey
                    );

                if (linkedUser != null)
                {
                    if (!linkedUser.IsApproved)
                    {
                        await _signInManager.SignOutAsync();

                        TempData["Error"] =
                            "Your account is waiting for administrator approval.";

                        return RedirectToAction(
                            nameof(Login)
                        );
                    }

                    if (!linkedUser.IsActive)
                    {
                        await _signInManager.SignOutAsync();

                        TempData["Error"] =
                            "Your account is currently inactive.";

                        return RedirectToAction(
                            nameof(Login)
                        );
                    }

                    return await RedirectUserByRole(
                        linkedUser
                    );
                }

                return RedirectToAction(
                    "Index",
                    "Home"
                );
            }


            // -----------------------------------------------------
            // Get information provided by Google.
            // -----------------------------------------------------

            var email =
                info.Principal.FindFirst(
                    System.Security.Claims.ClaimTypes.Email
                )?.Value;

            var name =
                info.Principal.FindFirst(
                    System.Security.Claims.ClaimTypes.Name
                )?.Value;


            if (string.IsNullOrEmpty(email))
            {
                TempData["Error"] =
                    "Google did not provide an email address.";

                return RedirectToAction(
                    nameof(Login)
                );
            }


            // -----------------------------------------------------
            // Check whether an application account already exists
            // with this email address.
            // -----------------------------------------------------

            var existingUser =
                await _userManager.FindByEmailAsync(email);


            if (existingUser != null)
            {
                TempData["Error"] =
                    "An account already exists with this email. " +
                    "Please use your existing login.";

                return RedirectToAction(
                    nameof(Login)
                );
            }


            // -----------------------------------------------------
            // Store Google information for account setup.
            // -----------------------------------------------------

            TempData["GoogleEmail"] = email;

            TempData["GoogleName"] =
                string.IsNullOrEmpty(name)
                    ? email
                    : name;


            return RedirectToAction(
                nameof(GoogleRegister)
            );
        }


        // =========================================================
        // GOOGLE ACCOUNT SETUP - GET
        // =========================================================

        [HttpGet]
        public IActionResult GoogleRegister()
        {
            var email =
                TempData["GoogleEmail"]?.ToString();

            var name =
                TempData["GoogleName"]?.ToString();


            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction(
                    nameof(Login)
                );
            }


            TempData.Keep("GoogleEmail");
            TempData.Keep("GoogleName");


            var model = new GoogleRegisterViewModel
            {
                Email = email,
                Name = name ?? email
            };


            return View(model);
        }


        // =========================================================
        // GOOGLE ACCOUNT SETUP - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GoogleRegister(
            GoogleRegisterViewModel model)
        {
            var email =
                TempData["GoogleEmail"]?.ToString();

            var googleName =
                TempData["GoogleName"]?.ToString();


            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction(
                    nameof(Login)
                );
            }


            TempData.Keep("GoogleEmail");
            TempData.Keep("GoogleName");


            if (!ModelState.IsValid)
            {
                return View(model);
            }


            // Retrieve Google authentication information.
            var info =
                await _signInManager.GetExternalLoginInfoAsync();


            if (info == null)
            {
                ModelState.AddModelError(
                    "",
                    "Google authentication session expired. " +
                    "Please try again."
                );

                return View(model);
            }


            // Make sure the email wasn't registered while
            // the user was completing the form.
            var existingUser =
                await _userManager.FindByEmailAsync(email);


            if (existingUser != null)
            {
                ModelState.AddModelError(
                    "",
                    "An account with this email already exists."
                );

                return View(model);
            }


            // Create the Identity user.
            var user = new Users
            {
                UserName = email,
                Email = email,
                FullName = model.Name,
                RequestedRole = model.RoleName,
                IsActive = true,
                IsApproved = false,

                // Google already verified the email.
                EmailConfirmed = true
            };


            // Create user without a password because Google
            // is the authentication provider.
            var result =
                await _userManager.CreateAsync(user);


            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        "",
                        error.Description
                    );
                }

                return View(model);
            }


            // Link the Google account to the Identity user.
            var loginResult =
                await _userManager.AddLoginAsync(
                    user,
                    info
                );


            if (!loginResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                foreach (var error in loginResult.Errors)
                {
                    ModelState.AddModelError(
                        "",
                        error.Description
                    );
                }

                return View(model);
            }


            // Do NOT sign the user in.
            //
            // The user must first be approved by an Admin.
            //
            // UserController.Approve() will later:
            //
            // IsApproved = true
            // RequestedRole -> actual Identity role

            TempData.Remove("GoogleEmail");
            TempData.Remove("GoogleName");


            return RedirectToAction(
                nameof(PendingApproval)
            );
        }


        // =========================================================
        // PENDING APPROVAL
        // =========================================================

        [HttpGet]
        public IActionResult PendingApproval()
        {
            return View();
        }


        // =========================================================
        // LOGOUT
        // =========================================================

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction(
                nameof(Login)
            );
        }


        // =========================================================
        // ROLE REDIRECTION
        // =========================================================

        private async Task<IActionResult> RedirectUserByRole(
            Users user)
        {
            var roles =
                await _userManager.GetRolesAsync(user);


            if (roles.Contains("Admin"))
            {
                return RedirectToAction(
                    "Index",
                    "Admin"
                );
            }

            if (roles.Contains("Doctor"))
            {
                return RedirectToAction(
                    "Index",
                    "Prescription"
                );
            }

            if (roles.Contains("Pharmacist"))
            {
                return RedirectToAction(
                    "Index",
                    "Pharmacist"
                );
            }

            if (roles.Contains("StoreKeeper"))
            {
                return RedirectToAction(
                    "Index",
                    "Medicine"
                );
            }

            if (roles.Contains("Cashier"))
            {
                return RedirectToAction(
                    "Index",
                    "Cashier"
                );
            }


            return RedirectToAction(
                "Index",
                "Home"
            );
        }
    }
}
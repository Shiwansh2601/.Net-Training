using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using EmployeeManagementApp.Data;
using EmployeeManagementApp.Models;
using EmployeeManagementApp.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EmployeeManagementApp.Controllers
{
    /// <summary>
    /// Controller handling Authentication (Login/Register/Logout) and Authorization (Access Denied).
    /// Uses ASP.NET Core Cookie Authentication.
    /// </summary>
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AccountController> _logger;

        // ApplicationDbContext and ILogger are injected via Dependency Injection (DI)
        public AccountController(ApplicationDbContext context, ILogger<AccountController> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Login Operations

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            // If already authenticated, redirect to Employee Dashboard
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Employee");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken] // Protects against Cross-Site Request Forgery (CSRF)
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                // 1. Look up user by Email in the database
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == model.Email.ToLower());

                // 2. Validate user existence and password hash
                if (user == null || !DbInitializer.VerifyPassword(model.Password, user.PasswordHash))
                {
                    ModelState.AddModelError(string.Empty, "Invalid email address or password.");
                    return View(model);
                }

                // 3. Create Claims: key-value pairs representing user identity and privileges
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.FullName),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role) // Enables [Authorize(Roles = "Admin")]
                };

                // 4. Create ClaimsIdentity specifying the authentication scheme
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                // 5. Authentication properties (Persistent cookie if "Remember Me" is checked)
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe,
                    ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(7) : DateTimeOffset.UtcNow.AddHours(2)
                };

                // 6. Sign in the user: issues an encrypted authentication cookie to the browser
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                _logger.LogInformation("User {Email} logged in successfully with Role {Role}.", user.Email, user.Role);

                // Set a temporary success notification using TempData (persists across redirect)
                TempData["SuccessMessage"] = $"Welcome back, {user.FullName}!";

                // 7. Safe redirection: prevent open redirect attacks
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }

                return RedirectToAction("Index", "Employee");
            }
            catch (Exception ex)
            {
                // Exception Handling: log unexpected errors and display a friendly message
                _logger.LogError(ex, "Exception occurred during Login for user {Email}", model.Email);
                ModelState.AddModelError(string.Empty, "An unexpected server error occurred during login. Please try again.");
                return View(model);
            }
        }

        #endregion

        #region Register Operations

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                // Check for duplicate email
                var emailExists = await _context.Users.AnyAsync(u => u.Email.ToLower() == model.Email.ToLower());
                if (emailExists)
                {
                    ModelState.AddModelError("Email", "An account with this email address already exists.");
                    return View(model);
                }

                // Create new user record
                var user = new User
                {
                    FullName = model.FullName,
                    Email = model.Email.Trim().ToLower(),
                    PasswordHash = DbInitializer.HashPassword(model.Password),
                    Role = model.Role, // "Admin" or "User"
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation("New user registered: {Email} as {Role}", user.Email, user.Role);

                TempData["SuccessMessage"] = "Registration successful! You can now log in with your credentials.";
                return RedirectToAction(nameof(Login));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while registering user {Email}", model.Email);
                ModelState.AddModelError(string.Empty, "Unable to complete registration. Please try again later.");
                return View(model);
            }
        }

        #endregion

        #region Logout & Access Denied

        // POST / GET: /Account/Logout
        [HttpPost]
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            // Clears the user's authentication cookie
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["SuccessMessage"] = "You have been logged out successfully.";
            return RedirectToAction(nameof(Login));
        }

        // GET: /Account/AccessDenied
        // Rendered when an authorized user attempts to access an action requiring higher privileges (e.g. Admin role)
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        #endregion
    }
}

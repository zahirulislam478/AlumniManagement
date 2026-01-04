using AlumniManagement.Infrastructure.Data;
using AlumniManagement.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Alumni_Management.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly AlumniDbContext _context;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            AlumniDbContext context,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, bool rememberMe, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            try
            {
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    ModelState.AddModelError(string.Empty, "Email and password are required.");
                    return View();
                }

                _logger.LogInformation($"Login attempt for email: {email}");

                // Find user by email
                var user = await _userManager.FindByEmailAsync(email);

                if (user == null)
                {
                    _logger.LogWarning($"User not found with email: {email}");
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return View();
                }

                _logger.LogInformation($"User found: ID={user.Id}, Email={user.Email}, UserName={user.UserName}, IsActive={user.IsActive}");

                // Check if user is active
                if (!user.IsActive)
                {
                    // For development, auto-activate
                    _logger.LogWarning($"Auto-activating user in development: {email}");
                    user.IsActive = true;
                    user.EmailConfirmed = true;
                    var updateResult = await _userManager.UpdateAsync(user);

                    if (updateResult.Succeeded)
                    {
                        TempData["Warning"] = "Account auto-activated for testing.";
                    }
                }

                // IMPORTANT: Debug password verification
                _logger.LogInformation($"Attempting password verification for user: {user.UserName}");

                // Method 1: Check password directly
                var passwordValid = await _userManager.CheckPasswordAsync(user, password);
                _logger.LogInformation($"Password check result: {passwordValid}");

                if (!passwordValid)
                {
                    // Check what password hash is stored
                    _logger.LogInformation($"Stored password hash: {user.PasswordHash}");
                    ModelState.AddModelError(string.Empty, "Invalid password.");
                    return View();
                }

                // Method 2: Sign in using the SignInManager
                // Use UserName for sign in (Identity often uses UserName, not Email)
                var signInResult = await _signInManager.PasswordSignInAsync(
                    user.UserName,  // Use UserName here
                    password,
                    rememberMe,
                    lockoutOnFailure: false);  // Set to false for debugging

                _logger.LogInformation($"SignIn result: Succeeded={signInResult.Succeeded}, IsLockedOut={signInResult.IsLockedOut}, IsNotAllowed={signInResult.IsNotAllowed}, RequiresTwoFactor={signInResult.RequiresTwoFactor}");

                if (signInResult.Succeeded)
                {
                    _logger.LogInformation($"User {email} logged in successfully.");

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                        return LocalRedirect(returnUrl);
                    else
                        return RedirectToAction("Index", "Dashboard");
                }

                if (signInResult.IsLockedOut)
                {
                    _logger.LogWarning($"User {email} is locked out.");
                    return View("Lockout");
                }

                if (signInResult.IsNotAllowed)
                {
                    // Check if email needs confirmation
                    if (!user.EmailConfirmed)
                    {
                        ModelState.AddModelError(string.Empty, "Please confirm your email address before logging in.");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Account login not allowed.");
                    }
                    return View();
                }

                // If we get here, sign in failed but password check passed
                // This might be a cookie/authentication issue
                _logger.LogWarning($"SignIn failed but password check passed. Trying manual sign in.");

                // Try manual sign in as fallback
                await _signInManager.SignInAsync(user, rememberMe);
                _logger.LogInformation($"Manual sign in successful for {email}");

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return LocalRedirect(returnUrl);
                else
                    return RedirectToAction("Index", "Dashboard");

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Login error for email: {email}");
                ModelState.AddModelError(string.Empty, $"An error occurred during login: {ex.Message}");
                return View();
            }
        }

        [HttpGet]
        public IActionResult Register()
        {
            try
            {
                // Load institutions and check if any exist
                var institutions = _context.Institutions
                    .Where(i => i.IsActive)
                    .OrderBy(i => i.InstitutionName)
                    .ToList();

                ViewBag.Institutions = institutions;

                // For debugging - add institution count to ViewBag
                ViewBag.InstitutionCount = institutions.Count;
                ViewBag.HasInstitutions = institutions.Any();

                // If no institutions, show warning
                if (!institutions.Any())
                {
                    ViewBag.ErrorMessage = "No institutions available for registration. Please contact administrator.";
                }

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading institutions for registration");
                ViewBag.ErrorMessage = "Unable to load institutions. Please try again later.";
                ViewBag.Institutions = new List<Institution>();
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string email, string password, string confirmPassword, string phoneNumber, int institutionId)
        {
            try
            {
                // Reload institutions for the view
                var institutions = _context.Institutions
                    .Where(i => i.IsActive)
                    .OrderBy(i => i.InstitutionName)
                    .ToList();

                ViewBag.Institutions = institutions;
                ViewBag.InstitutionCount = institutions.Count;
                ViewBag.HasInstitutions = institutions.Any();

                // Check if email already exists
                var existingUser = await _userManager.FindByEmailAsync(email);
                if (existingUser != null)
                {
                    ModelState.AddModelError(string.Empty, "Email is already registered.");
                    return View();
                }

                if (password != confirmPassword)
                {
                    ModelState.AddModelError(string.Empty, "Passwords do not match.");
                    return View();
                }

                // Validate institution exists
                var institution = await _context.Institutions.FindAsync(institutionId);
                if (institution == null)
                {
                    ModelState.AddModelError(string.Empty, "Selected institution is invalid.");
                    return View();
                }

                var user = new User
                {
                    UserName = email,
                    Email = email,
                    NormalizedUserName = email.ToUpper(),
                    NormalizedEmail = email.ToUpper(),
                    PhoneNumber = phoneNumber,
                    InstitutionId = institutionId,
                    IsActive = false,
                    CreatedAt = DateTime.UtcNow,
                    EmailConfirmed = false
                };

                var result = await _userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Student");

                    TempData["Success"] = $"Registration successful! Please wait for {institution.InstitutionName} admin approval.";
                    return RedirectToAction("Login");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Registration error for email: {Email}", email);
                ModelState.AddModelError(string.Empty, "An error occurred during registration.");
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // Add a debug action to check institutions
        [HttpGet]
        public IActionResult DebugInstitutions()
        {
            var institutions = _context.Institutions.ToList();
            return Json(new
            {
                Count = institutions.Count,
                Institutions = institutions.Select(i => new {
                    i.InstitutionId,
                    i.InstitutionName,
                    i.IsActive
                })
            });
        }
    }
}
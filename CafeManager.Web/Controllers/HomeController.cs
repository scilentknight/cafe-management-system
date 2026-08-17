using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

/// <summary>
/// Handles landing page, login, registration, and public-facing pages.
/// </summary>
public class HomeController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IAuditLogService _auditLogService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IAuditLogService auditLogService,
        ILogger<HomeController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _auditLogService = auditLogService;
        _logger = logger;
    }

    private Task LogAuditAsync(string? userId, string action, string entity, string? entityId = null) =>
        _auditLogService.LogAsync(
            userId,
            action,
            entity,
            entityId,
            HttpContext.Connection.RemoteIpAddress?.ToString(),
            Request.Headers.UserAgent.ToString());

    /// <summary>
    /// Landing page — redirects authenticated users to Dashboard.
    /// </summary>
    [AllowAnonymous]
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard");
        }
        return View();
    }

    /// <summary>
    /// Login page.
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard");
        }
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    /// <summary>
    /// Process login form submission.
    /// </summary>
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Support login with either username or email
        var user = await _userManager.FindByEmailAsync(model.UsernameOrEmail)
                   ?? await _userManager.FindByNameAsync(model.UsernameOrEmail);

        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Your account has been deactivated. Contact an administrator.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user.UserName!,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            // Update last login timestamp
            user.LastLoginAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("User {UserName} logged in.", user.UserName);
            await LogAuditAsync(user.Id, "Login", "User", user.Id);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Dashboard");
        }

        if (result.IsLockedOut)
        {
            _logger.LogWarning("User {UserName} account locked out.", user.UserName);
            await LogAuditAsync(user.Id, "LoginLockedOut", "User", user.Id);
            ModelState.AddModelError(string.Empty, "Account locked out. Please try again later.");
            return View(model);
        }

        await LogAuditAsync(user.Id, "LoginFailed", "User", user.Id);
        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        return View(model);
    }

    /// <summary>
    /// Registration page.
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard");
        }
        return View();
    }

    /// <summary>
    /// Process registration form submission.
    /// </summary>
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Check duplicate email
        var existingEmail = await _userManager.FindByEmailAsync(model.Email);
        if (existingEmail != null)
        {
            ModelState.AddModelError("Email", "An account with this email already exists.");
            return View(model);
        }

        // Check duplicate username
        var existingUsername = await _userManager.FindByNameAsync(model.Username);
        if (existingUsername != null)
        {
            ModelState.AddModelError("Username", "This username is already taken.");
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Username,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            PhoneNumber = model.Phone,
            EmailConfirmed = true, // Auto-confirm for now
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            // Default role for self-registered users
            await _userManager.AddToRoleAsync(user, Constants.Roles.Staff);
            _logger.LogInformation("User {UserName} registered successfully.", user.UserName);
            await LogAuditAsync(user.Id, "Register", "User", user.Id);

            TempData["SuccessMessage"] = "Registration successful! Please log in.";
            return RedirectToAction("Login");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    /// <summary>
    /// Forgot password page (placeholder flow).
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            ModelState.AddModelError("", "Email is required.");
            return View();
        }

        var user = await _userManager.FindByEmailAsync(email);
        // Always show success to prevent email enumeration
        TempData["SuccessMessage"] = "If an account with that email exists, we've sent password reset instructions.";
        return View();
    }

    /// <summary>
    /// Logout.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var user = await _userManager.GetUserAsync(User);
        await _signInManager.SignOutAsync();
        _logger.LogInformation("User logged out.");
        await LogAuditAsync(user?.Id, "Logout", "User", user?.Id);
        return RedirectToAction("Index");
    }

    /// <summary>
    /// Access denied page.
    /// </summary>
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }

    /// <summary>
    /// Generic error page shown by the production exception handler
    /// (see Program.cs: app.UseExceptionHandler("/Home/Error")).
    /// </summary>
    [AllowAnonymous]
    [Route("/Home/Error")]
    public IActionResult Error()
    {
        var model = new ErrorViewModel
        {
            RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
        };
        return View(model);
    }

    /// <summary>
    /// Reached via app.UseStatusCodePagesWithReExecute for any response
    /// (404, 403, etc.) that reached the end of the pipeline with no body.
    /// </summary>
    [AllowAnonymous]
    [Route("/Home/StatusCode/{code:int}")]
    public IActionResult StatusCodeHandler(int code)
    {
        if (code == 404)
        {
            Response.StatusCode = 404;
            return View("NotFound");
        }

        if (code == 403)
        {
            Response.StatusCode = 403;
            return View("AccessDenied");
        }

        Response.StatusCode = code;
        return View("Error", new ErrorViewModel
        {
            RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}

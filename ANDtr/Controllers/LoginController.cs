using ANDtr.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ANDtr.Controllers;

public class LoginController : Controller
{
    private readonly SignInManager<AppUser> _signInManager;   // logs people in and out (the cookie)
    private readonly UserManager<AppUser> _userManager;       // creates/finds accounts

    public LoginController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    // GET /Login  ->  Views/Login/Index.cshtml
    // returnUrl is set when someone was bounced here from a page that needs a login
    public IActionResult Index(string? returnUrl = null)
    {
        // Already logged in? Skip the form and go where they belong
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectForSignedInUser();
        }
        ViewData["ReturnUrl"] = returnUrl;
        return View(new AuthForm());
    }

    // POST /Login  (the form's Login button)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(AuthForm form, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
        {
            return View(form);   // a box was left empty - show the page again with the message
        }

        // The box says "Email or Username", so if they typed an email, look up that account's username
        var user = await _userManager.FindByNameAsync(form.Username)
                   ?? await _userManager.FindByEmailAsync(form.Username);

        if (user != null)
        {
            // lockoutOnFailure: wrong passwords are counted, and too many lock the account (see Program.cs)
            var result = await _signInManager.PasswordSignInAsync(
                user, form.Password, isPersistent: false, lockoutOnFailure: true);

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Too many failed attempts. Try again in 5 minutes.");
                return View(form);
            }

            if (result.Succeeded)
            {
                // Go back to the page they were trying to reach, but only if it's on our own site
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return LocalRedirect(returnUrl);
                }
                return await RedirectToHomeFor(user);
            }
        }

        // Same message whether the username or the password was wrong,
        // so nobody can use this page to find out which usernames exist
        ModelState.AddModelError(string.Empty, "Invalid username or password.");
        return View(form);
    }

    // GET /Login/SignUp  ->  Views/Login/SignUp.cshtml
    public IActionResult SignUp()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectForSignedInUser();
        }
        return View(new AuthForm());
    }

    // POST /Login/SignUp  (the form's Sign Up button)
    // Anyone who signs up is a Customer. Employee accounts are created by the app, not by sign up.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignUp(AuthForm form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var user = new AppUser
        {
            UserName = form.Username,
            Email = form.Username.Contains('@') ? form.Username : null,
        };

        // Checks the password rules, hashes the password and saves the account
        var result = await _userManager.CreateAsync(user, form.Password);
        if (!result.Succeeded)
        {
            // e.g. "Username 'bob' is already taken.", "Passwords must have at least one digit."
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(form);
        }

        await _userManager.AddToRoleAsync(user, Roles.Customer);
        await _signInManager.SignInAsync(user, isPersistent: false);   // log them straight in
        return await RedirectToHomeFor(user);
    }

    // POST /Login/Logout  (the Log out item in the navbar menu)
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout(string? returnUrl = null)
    {
        await _signInManager.SignOutAsync();
        // "Switch account" sends them on to the login page; the navbar's Log out goes home
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }
        return RedirectToAction("Index", "Home");
    }

    // GET /Login/AccessDenied
    // Where Identity sends someone who IS logged in but lacks the role for a page
    // (e.g. a customer opening /Employee). Set up in Program.cs.
    public IActionResult AccessDenied(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    // Employees go to the search page; customers have no page of their own yet
    private async Task<IActionResult> RedirectToHomeFor(AppUser user)
    {
        if (await _userManager.IsInRoleAsync(user, Roles.Employee))
        {
            return RedirectToAction("Index", "Employee");
        }
        // TODO: send customers to their "shared with you" page once it exists
        return RedirectToAction("Index", "Home");
    }

    // Same idea for someone whose login cookie is already set (uses the roles stored in the cookie)
    private IActionResult RedirectForSignedInUser()
    {
        return User.IsInRole(Roles.Employee)
            ? RedirectToAction("Index", "Employee")
            : RedirectToAction("Index", "Home");
    }
}

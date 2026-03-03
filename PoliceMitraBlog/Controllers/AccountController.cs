using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PoliceMitraBlog.Models;

namespace PoliceMitraBlog.Controllers;

public class AccountController(
    SignInManager<IdentityUser> signInManager,
    ILogger<AccountController> logger) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Admin");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await signInManager.PasswordSignInAsync(
            model.UserName,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            logger.LogInformation("Admin user logged in: {UserName}", model.UserName);
            return LocalRedirect(returnUrl ?? Url.Action("Index", "Admin")!);
        }

        if (result.IsLockedOut)
        {
            logger.LogWarning("Account locked out: {UserName}", model.UserName);
            ModelState.AddModelError(string.Empty, "खाते तात्पुरते लॉक आहे. कृपया 15 मिनिटांनंतर प्रयत्न करा.");
            return View(model);
        }

        ModelState.AddModelError(string.Empty, "चुकीचे Username किंवा Password.");
        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        logger.LogInformation("Admin user logged out");
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied()
    {
        return View();
    }
}

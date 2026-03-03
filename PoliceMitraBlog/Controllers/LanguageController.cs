using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace PoliceMitraBlog.Controllers;

/// <summary>
/// Handles culture/language switching via cookie.
/// </summary>
public class LanguageController : Controller
{
    /// <summary>
    /// Sets the culture cookie and redirects back.
    /// </summary>
    [HttpGet]
    public IActionResult Set(string culture, string? returnUrl)
    {
        if (culture is not ("mr" or "en"))
        {
            culture = "mr";
        }

        Response.Cookies.Append(
            ".PoliceMitra.Culture",
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
                HttpOnly = true,
                Secure = true
            });

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }
}

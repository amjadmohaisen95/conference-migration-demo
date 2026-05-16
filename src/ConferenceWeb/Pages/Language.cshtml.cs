using ConferenceWeb.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConferenceWeb.Pages;

public class LanguageModel : PageModel
{
    public IActionResult OnPost(string lang, string? returnUrl)
    {
        if (lang != "en" && lang != "ar") lang = "en";
        Response.Cookies.Append(LanguageMiddleware.CookieName, lang, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            HttpOnly = false,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
        });
        return Redirect(SafeLocalUrl(returnUrl));
    }

    private string SafeLocalUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return "/";
        if (!Url.IsLocalUrl(url)) return "/";
        return url;
    }
}

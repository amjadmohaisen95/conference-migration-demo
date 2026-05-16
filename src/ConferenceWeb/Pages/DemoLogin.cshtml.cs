using ConferenceWeb.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConferenceWeb.Pages;

public class DemoLoginModel : PageModel
{
    // TODO: SAML / OIDC integration — pending client confirmation of IdP.
    // For the demo we set a cookie carrying a fake username; remove this page
    // entirely once real auth is wired up.

    public IActionResult OnPost(string? returnUrl)
    {
        Response.Cookies.Append(DemoAuth.CookieName, "demo.user@example.ae", new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddHours(8),
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
        });
        return Redirect(SafeLocalUrl(returnUrl));
    }

    public IActionResult OnPostLogout(string? returnUrl)
    {
        Response.Cookies.Delete(DemoAuth.CookieName);
        return Redirect(SafeLocalUrl(returnUrl));
    }

    private string SafeLocalUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url) || !Url.IsLocalUrl(url)) return "/";
        return url;
    }
}

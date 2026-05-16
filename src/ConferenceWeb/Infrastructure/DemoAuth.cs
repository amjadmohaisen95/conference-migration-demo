namespace ConferenceWeb.Infrastructure;

/// <summary>
/// Phase 1 placeholder for SAML / OIDC. The "Login (Demo)" button sets a fake
/// user-name cookie that the layout reads to show the navbar in "signed-in"
/// mode. This is intentionally trivial and will be replaced when the real
/// identity provider is wired up.
/// </summary>
public static class DemoAuth
{
    public const string CookieName = "ui.demoUser";

    public static string? CurrentUser(HttpContext ctx) =>
        ctx.Request.Cookies.TryGetValue(CookieName, out var v) ? v : null;
}

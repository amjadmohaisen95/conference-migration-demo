namespace ConferenceWeb.Infrastructure;

/// <summary>
/// Reads the language preference from a cookie and stashes it on
/// HttpContext.Items so Razor pages and the typed HttpClient can pick it up
/// without each one re-reading the cookie.
/// </summary>
public class LanguageMiddleware
{
    public const string CookieName = "ui.lang";
    public const string ContextKey = "ui.lang";

    private readonly RequestDelegate _next;
    public LanguageMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext ctx)
    {
        string lang = "en";
        if (ctx.Request.Cookies.TryGetValue(CookieName, out var c) && (c == "en" || c == "ar"))
        {
            lang = c;
        }
        ctx.Items[ContextKey] = lang;
        await _next(ctx);
    }
}

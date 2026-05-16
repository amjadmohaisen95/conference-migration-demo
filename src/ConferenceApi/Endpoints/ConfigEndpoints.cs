using ConferenceApi.Dtos;

namespace ConferenceApi.Endpoints;

public static class ConfigEndpoints
{
    public static void MapConfigEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/config/languages", () => new LanguageDto[]
        {
            new("en", "English"),
            new("ar", "العربية"),
        }).WithTags("Config");

        // A tiny readiness probe the deploy script's curl loop can hit.
        app.MapGet("/api/config/health", () => Results.Ok(new { ok = true, time = DateTime.UtcNow }))
           .WithTags("Config");
    }
}

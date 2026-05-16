using ConferenceApi.Data;
using ConferenceApi.Endpoints;
using ConferenceApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// TODO: SAML / OIDC integration — pending IdP confirmation. The Phase 1 demo
// intentionally runs anonymously.

builder.Services.AddDbContext<ConferenceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<PayrollService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Conference Migration API", Version = "v1",
        Description = "Phase 1 demo. Includes clean REST (/api/*) and legacy OutSystems-shaped (/AnnualConference_IS/*) Payroll endpoints." });
});

const string CorsPolicy = "WebOrigin";
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(opts =>
{
    opts.AddPolicy(CorsPolicy, p =>
    {
        if (allowedOrigins.Length > 0)
        {
            p.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
        }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ConferenceDbContext>();
    db.Database.Migrate();
    await DemoSeed.EnsureSeededAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(CorsPolicy);

app.MapEmployeeEndpoints();
app.MapConferenceEndpoints();
app.MapPayrollEndpoints();
app.MapPayrollLegacyEndpoints();
app.MapLookupEndpoints();
app.MapConfigEndpoints();

app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();

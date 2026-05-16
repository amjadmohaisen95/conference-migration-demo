using ConferenceWeb.Infrastructure;
using ConferenceWeb.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();

var apiBaseUrl = builder.Configuration["ConferenceApi:BaseUrl"]
    ?? throw new InvalidOperationException("ConferenceApi:BaseUrl is not configured.");

builder.Services.AddHttpClient<IConferenceApiClient, ConferenceApiClient>(c =>
{
    c.BaseAddress = new Uri(apiBaseUrl);
    c.Timeout = TimeSpan.FromSeconds(30);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseMiddleware<LanguageMiddleware>();
app.MapRazorPages();

app.Run();

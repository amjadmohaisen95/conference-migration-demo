using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ConferenceWeb.Infrastructure;
using ConferenceWeb.Models;

namespace ConferenceWeb.Services;

public class ConferenceApiClient : IConferenceApiClient
{
    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _ctx;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public ConferenceApiClient(HttpClient http, IHttpContextAccessor ctx)
    {
        _http = http;
        _ctx = ctx;
    }

    private string Lang => _ctx.HttpContext?.Items[LanguageMiddleware.ContextKey] as string ?? "en";

    public async Task<PagedResult<EmployeeListItem>> ListEmployeesAsync(
        string? search, int page, int pageSize, string sortBy, string sortDir, CancellationToken ct)
    {
        var qs = new List<string>
        {
            $"page={page}", $"pageSize={pageSize}",
            $"sortBy={Uri.EscapeDataString(sortBy)}", $"sortDir={Uri.EscapeDataString(sortDir)}",
            $"lang={Lang}",
        };
        if (!string.IsNullOrWhiteSpace(search)) qs.Add($"search={Uri.EscapeDataString(search)}");
        return await _http.GetFromJsonAsync<PagedResult<EmployeeListItem>>(
                   $"api/employees?{string.Join("&", qs)}", Json, ct)
               ?? new PagedResult<EmployeeListItem>();
    }

    public async Task<EmployeeDetail?> GetEmployeeAsync(long id, CancellationToken ct)
    {
        using var resp = await _http.GetAsync($"api/employees/{id}", ct);
        if (resp.StatusCode == HttpStatusCode.NotFound) return null;
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<EmployeeDetail>(Json, ct);
    }

    public async Task<PagedResult<ConferenceListItem>> ListConferencesAsync(int page, int pageSize, int? statusId, CancellationToken ct)
    {
        var qs = new List<string> { $"page={page}", $"pageSize={pageSize}", $"lang={Lang}" };
        if (statusId.HasValue) qs.Add($"statusId={statusId.Value}");
        return await _http.GetFromJsonAsync<PagedResult<ConferenceListItem>>(
                   $"api/conferences?{string.Join("&", qs)}", Json, ct)
               ?? new PagedResult<ConferenceListItem>();
    }

    public async Task<ConferenceDetail?> GetConferenceAsync(long id, CancellationToken ct)
    {
        using var resp = await _http.GetAsync($"api/conferences/{id}", ct);
        if (resp.StatusCode == HttpStatusCode.NotFound) return null;
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<ConferenceDetail>(Json, ct);
    }

    public async Task<PagedResult<PayrollListItem>> ListPayrollsAsync(int page, int pageSize, int? statusId, long? employeeId, CancellationToken ct)
    {
        var qs = new List<string> { $"page={page}", $"pageSize={pageSize}" };
        if (statusId.HasValue) qs.Add($"statusId={statusId.Value}");
        if (employeeId.HasValue) qs.Add($"employeeId={employeeId.Value}");
        return await _http.GetFromJsonAsync<PagedResult<PayrollListItem>>(
                   $"api/payrolls?{string.Join("&", qs)}", Json, ct)
               ?? new PagedResult<PayrollListItem>();
    }

    public async Task<PayrollListItem?> CreatePayrollCleanAsync(PayrollWriteModel model, CancellationToken ct)
    {
        using var resp = await _http.PostAsJsonAsync("api/payrolls", model, Json, ct);
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<PayrollListItem>(Json, ct);
    }

    public async Task<(bool Ok, IDictionary<string, string[]>? Errors)> ValidateCreate(PayrollWriteModel model)
    {
        var e = new Dictionary<string, string[]>();
        if (!model.EmployeeId.HasValue || model.EmployeeId <= 0) e[nameof(model.EmployeeId)] = new[] { "Required." };
        if (!model.Amount.HasValue || model.Amount <= 0) e[nameof(model.Amount)] = new[] { "Amount must be > 0." };
        if (!model.AllowanceTypeId.HasValue) e[nameof(model.AllowanceTypeId)] = new[] { "Required." };
        if (!model.StatusId.HasValue) e[nameof(model.StatusId)] = new[] { "Required." };
        return Task.FromResult(e.Count == 0 ? (true, (IDictionary<string, string[]>?)null) : (false, (IDictionary<string, string[]>?)e)).Result;
    }

    public async Task<PayrollLegacyResponse> CreatePayrollLegacyAsync(PayrollWriteModel model, CancellationToken ct)
    {
        using var resp = await _http.PostAsJsonAsync("AnnualConference_IS/rest/PAYROLL/createPayroll", model, Json, ct);
        var body = await resp.Content.ReadFromJsonAsync<PayrollLegacyResponse>(Json, ct);
        return body ?? new PayrollLegacyResponse { Success = false, Message = "Empty response from legacy endpoint." };
    }

    public Task<List<LookupOption>> GetAllowanceTypesAsync(CancellationToken ct) => GetLookup("api/allowance-types", ct);
    public Task<List<LookupOption>> GetPayrollStatusesAsync(CancellationToken ct) => GetLookup("api/payroll-statuses", ct);
    public Task<List<LookupOption>> GetConferenceStatusesAsync(CancellationToken ct) => GetLookup("api/conference-statuses", ct);

    private async Task<List<LookupOption>> GetLookup(string url, CancellationToken ct) =>
        await _http.GetFromJsonAsync<List<LookupOption>>(url, Json, ct) ?? new List<LookupOption>();
}

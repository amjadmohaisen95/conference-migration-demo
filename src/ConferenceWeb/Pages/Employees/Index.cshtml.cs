using ConferenceWeb.Models;
using ConferenceWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConferenceWeb.Pages.Employees;

public class IndexModel : PageModel
{
    private readonly IConferenceApiClient _api;

    public IndexModel(IConferenceApiClient api) => _api = api;

    [BindProperty(SupportsGet = true)] public string? Q { get; set; }
    [BindProperty(SupportsGet = true, Name = "Page")] public int PageNumber { get; set; } = 1;
    [BindProperty(SupportsGet = true)] public int PageSize { get; set; } = 20;
    [BindProperty(SupportsGet = true)] public string SortBy { get; set; } = "Id";
    [BindProperty(SupportsGet = true)] public string SortDir { get; set; } = "asc";

    public PagedResult<EmployeeListItem> Result { get; private set; } = new();
    public bool LoadFailed { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        if (PageNumber < 1) PageNumber = 1;
        if (PageSize < 1 || PageSize > 200) PageSize = 20;

        try
        {
            Result = await _api.ListEmployeesAsync(Q, PageNumber, PageSize, SortBy, SortDir, ct);
        }
        catch
        {
            LoadFailed = true;
        }
    }

    /// <summary>
    /// AJAX handler used by the bilingual details modal. Returns the bilingual
    /// fields without forcing a cross-origin call to the API.
    /// </summary>
    public async Task<IActionResult> OnGetDetailAsync(long id, CancellationToken ct)
    {
        var dto = await _api.GetEmployeeAsync(id, ct);
        if (dto is null) return NotFound();
        return new JsonResult(dto);
    }

    public string SortHref(string col)
    {
        var nextDir = SortBy.Equals(col, StringComparison.OrdinalIgnoreCase) && SortDir == "asc" ? "desc" : "asc";
        var qs = new List<string>
        {
            $"SortBy={Uri.EscapeDataString(col)}",
            $"SortDir={nextDir}",
            $"Page=1",
            $"PageSize={PageSize}",
        };
        if (!string.IsNullOrWhiteSpace(Q)) qs.Add($"Q={Uri.EscapeDataString(Q)}");
        return "?" + string.Join("&", qs);
    }

    public string SortIcon(string col)
    {
        if (!SortBy.Equals(col, StringComparison.OrdinalIgnoreCase)) return "";
        return SortDir == "asc" ? "▲" : "▼";
    }

    public string PageHref(int targetPage)
    {
        var qs = new List<string>
        {
            $"Page={Math.Max(1, targetPage)}",
            $"PageSize={PageSize}",
            $"SortBy={Uri.EscapeDataString(SortBy)}",
            $"SortDir={SortDir}",
        };
        if (!string.IsNullOrWhiteSpace(Q)) qs.Add($"Q={Uri.EscapeDataString(Q)}");
        return "?" + string.Join("&", qs);
    }
}

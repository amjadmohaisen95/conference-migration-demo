using ConferenceWeb.Models;
using ConferenceWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConferenceWeb.Pages.Conferences;

public class IndexModel : PageModel
{
    private readonly IConferenceApiClient _api;
    public IndexModel(IConferenceApiClient api) => _api = api;

    [BindProperty(SupportsGet = true, Name = "Page")] public int PageNumber { get; set; } = 1;
    [BindProperty(SupportsGet = true)] public int? StatusId { get; set; }

    public PagedResult<ConferenceListItem> Result { get; private set; } = new();
    public List<LookupOption> Statuses { get; private set; } = new();
    public bool LoadFailed { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        try
        {
            Statuses = await _api.GetConferenceStatusesAsync(ct);
            Result = await _api.ListConferencesAsync(PageNumber, 20, StatusId, ct);
        }
        catch
        {
            LoadFailed = true;
        }
    }
}

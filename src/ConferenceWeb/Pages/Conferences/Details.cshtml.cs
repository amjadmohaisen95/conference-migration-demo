using ConferenceWeb.Models;
using ConferenceWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConferenceWeb.Pages.Conferences;

public class DetailsModel : PageModel
{
    private readonly IConferenceApiClient _api;
    public DetailsModel(IConferenceApiClient api) => _api = api;

    public ConferenceDetail? Conference { get; private set; }
    public bool LoadFailed { get; private set; }

    public async Task<IActionResult> OnGetAsync(long id, CancellationToken ct)
    {
        try
        {
            Conference = await _api.GetConferenceAsync(id, ct);
            if (Conference is null) return NotFound();
            return Page();
        }
        catch
        {
            LoadFailed = true;
            return Page();
        }
    }
}

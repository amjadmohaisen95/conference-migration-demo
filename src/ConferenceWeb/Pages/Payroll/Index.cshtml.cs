using ConferenceWeb.Models;
using ConferenceWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConferenceWeb.Pages.Payroll;

public class IndexModel : PageModel
{
    private readonly IConferenceApiClient _api;
    public IndexModel(IConferenceApiClient api) => _api = api;

    [BindProperty(SupportsGet = true, Name = "Page")] public int PageNumber { get; set; } = 1;
    [BindProperty(SupportsGet = true)] public int? StatusId { get; set; }
    [TempData] public string? FlashMessage { get; set; }

    public PagedResult<PayrollListItem> Result { get; private set; } = new();
    public List<LookupOption> Statuses { get; private set; } = new();
    public bool LoadFailed { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        try
        {
            Statuses = await _api.GetPayrollStatusesAsync(ct);
            Result = await _api.ListPayrollsAsync(PageNumber, 20, StatusId, null, ct);
        }
        catch
        {
            LoadFailed = true;
        }
    }

    /// <summary>
    /// AJAX handler that returns a preview of the legacy OutSystems-shaped
    /// request and response for a given payroll. We do NOT actually call the
    /// legacy endpoint here (createPayroll would insert a duplicate); we
    /// reconstruct what the wire payload looks like to demonstrate that the
    /// contract has been preserved.
    /// </summary>
    public async Task<IActionResult> OnGetLegacyAsync(long id, CancellationToken ct)
    {
        var paged = await _api.ListPayrollsAsync(1, 200, null, null, ct);
        var p = paged.Items.FirstOrDefault(x => x.Id == id);
        if (p is null) return NotFound();

        var legacyRequestBody = new
        {
            Id = p.Id,
            EmployeeId = p.EmployeeId,
            Amount = p.Amount,
            AllowanceTypeId = p.AllowanceTypeId,
            DaysCount = p.DaysCount,
            Justification = p.Justification,
            StatusId = p.StatusId,
            PaymentIssueDate = p.PaymentIssueDate?.ToString("o"),
            ConferenceEndRequestId = p.ConferenceEndRequestId,
        };

        var legacyResponseBody = new
        {
            Success = true,
            Message = "Payroll record retrieved through legacy facade.",
            PayrollId = p.Id,
        };

        return new JsonResult(new
        {
            url = "POST /AnnualConference_IS/rest/PAYROLL/createPayroll",
            request = legacyRequestBody,
            response = legacyResponseBody,
        });
    }
}

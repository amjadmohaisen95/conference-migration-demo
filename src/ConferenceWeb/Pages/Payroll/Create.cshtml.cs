using ConferenceWeb.Models;
using ConferenceWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConferenceWeb.Pages.Payroll;

public class CreateModel : PageModel
{
    private readonly IConferenceApiClient _api;
    public CreateModel(IConferenceApiClient api) => _api = api;

    [BindProperty] public PayrollWriteModel Input { get; set; } = new();
    public List<EmployeeListItem> Employees { get; private set; } = new();
    public List<LookupOption> AllowanceTypes { get; private set; } = new();
    public List<LookupOption> Statuses { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken ct)
    {
        await LoadDropdownsAsync(ct);
        // sensible default: UnderReview
        Input.StatusId ??= Statuses.FirstOrDefault()?.Id;
        Input.PaymentIssueDate ??= DateTime.Today;
        Input.DaysCount ??= 1;
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        await LoadDropdownsAsync(ct);

        // server-side validation matching API's rules
        var (ok, errors) = await _api.ValidateCreate(Input);
        if (!ok)
        {
            foreach (var (k, v) in errors!)
            {
                foreach (var msg in v) ModelState.AddModelError($"Input.{k}", msg);
            }
            return Page();
        }

        var created = await _api.CreatePayrollCleanAsync(Input, ct);
        if (created is null)
        {
            ModelState.AddModelError(string.Empty, "Failed to create the payroll. Try again.");
            return Page();
        }

        TempData["FlashMessage"] = $"Payroll #{created.Id} created.";
        return RedirectToPage("/Payroll/Index");
    }

    private async Task LoadDropdownsAsync(CancellationToken ct)
    {
        // employees: fetch up to 200 — Phase 1 demo data is well under that
        var paged = await _api.ListEmployeesAsync(null, 1, 200, "Id", "asc", ct);
        Employees = paged.Items;
        AllowanceTypes = await _api.GetAllowanceTypesAsync(ct);
        Statuses = await _api.GetPayrollStatusesAsync(ct);
    }
}

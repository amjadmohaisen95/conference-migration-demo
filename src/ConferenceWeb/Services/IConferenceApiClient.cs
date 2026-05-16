using ConferenceWeb.Models;

namespace ConferenceWeb.Services;

public interface IConferenceApiClient
{
    Task<PagedResult<EmployeeListItem>> ListEmployeesAsync(string? search, int page, int pageSize, string sortBy, string sortDir, CancellationToken ct);
    Task<EmployeeDetail?> GetEmployeeAsync(long id, CancellationToken ct);

    Task<PagedResult<ConferenceListItem>> ListConferencesAsync(int page, int pageSize, int? statusId, CancellationToken ct);
    Task<ConferenceDetail?> GetConferenceAsync(long id, CancellationToken ct);

    Task<PagedResult<PayrollListItem>> ListPayrollsAsync(int page, int pageSize, int? statusId, long? employeeId, CancellationToken ct);
    Task<PayrollListItem?> CreatePayrollCleanAsync(PayrollWriteModel model, CancellationToken ct);
    Task<(bool Ok, IDictionary<string, string[]>? Errors)> ValidateCreate(PayrollWriteModel model);
    Task<PayrollLegacyResponse> CreatePayrollLegacyAsync(PayrollWriteModel model, CancellationToken ct);

    Task<List<LookupOption>> GetAllowanceTypesAsync(CancellationToken ct);
    Task<List<LookupOption>> GetPayrollStatusesAsync(CancellationToken ct);
    Task<List<LookupOption>> GetConferenceStatusesAsync(CancellationToken ct);
}

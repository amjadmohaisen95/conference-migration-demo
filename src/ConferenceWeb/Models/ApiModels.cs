using System.Text.Json.Serialization;

namespace ConferenceWeb.Models;

public class PagedResult<T>
{
    [JsonPropertyName("items")] public List<T> Items { get; set; } = new();
    [JsonPropertyName("total")] public int Total { get; set; }
    [JsonPropertyName("page")] public int Page { get; set; }
    [JsonPropertyName("pageSize")] public int PageSize { get; set; }
    [JsonPropertyName("totalPages")] public int TotalPages { get; set; }
}

public class EmployeeListItem
{
    public long Id { get; set; }
    public string DisplayName { get; set; } = "";
    public string NameEn { get; set; } = "";
    public string NameAr { get; set; } = "";
    public string? DepartmentName { get; set; }
    public string? JobTitle { get; set; }
    public DateTime? HireDate { get; set; }
    public string? Email { get; set; }
}

public class EmployeeDetail
{
    public long Id { get; set; }
    public string NameEn { get; set; } = "";
    public string NameAr { get; set; } = "";
    public string? JobTitle { get; set; }
    public string? IdentityId { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public long? DepartmentId { get; set; }
    public string? DepartmentNameEn { get; set; }
    public string? DepartmentNameAr { get; set; }
    public DateTime? HireDate { get; set; }
}

public class ConferenceListItem
{
    public long Id { get; set; }
    public string DisplayName { get; set; } = "";
    public string NameEn { get; set; } = "";
    public string NameAr { get; set; } = "";
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? StatusId { get; set; }
    public string? StatusLabelEn { get; set; }
    public string? StatusLabelAr { get; set; }
    public bool? IsAnnual { get; set; }
}

public class ConferenceDetail
{
    public long Id { get; set; }
    public string NameEn { get; set; } = "";
    public string NameAr { get; set; } = "";
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool? IsAnnual { get; set; }
    public int? StatusId { get; set; }
    public string? StatusLabelEn { get; set; }
    public string? StatusLabelAr { get; set; }
    public int AttendeeCount { get; set; }
    public List<PayrollListItem> RelatedPayrolls { get; set; } = new();
}

public class PayrollListItem
{
    public long Id { get; set; }
    public long? EmployeeId { get; set; }
    public string? EmployeeNameEn { get; set; }
    public string? EmployeeNameAr { get; set; }
    public decimal? Amount { get; set; }
    public int? AllowanceTypeId { get; set; }
    public string? AllowanceLabelEn { get; set; }
    public string? AllowanceLabelAr { get; set; }
    public int? DaysCount { get; set; }
    public string? Justification { get; set; }
    public int? StatusId { get; set; }
    public string? StatusLabelEn { get; set; }
    public string? StatusLabelAr { get; set; }
    public DateTime? PaymentIssueDate { get; set; }
    public long? ConferenceEndRequestId { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PayrollWriteModel
{
    public long? Id { get; set; }
    public long? EmployeeId { get; set; }
    public decimal? Amount { get; set; }
    public int? AllowanceTypeId { get; set; }
    public int? DaysCount { get; set; }
    public string? Justification { get; set; }
    public int? StatusId { get; set; }
    public DateTime? PaymentIssueDate { get; set; }
    public long? ConferenceEndRequestId { get; set; }
}

public class PayrollLegacyResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public long? PayrollId { get; set; }
}

public class LookupOption
{
    public int Id { get; set; }
    public string LabelEn { get; set; } = "";
    public string LabelAr { get; set; } = "";
    public int Order { get; set; }
    public bool IsActive { get; set; }

    public string Display(string lang) =>
        string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(LabelAr)
            ? LabelAr : LabelEn;
}

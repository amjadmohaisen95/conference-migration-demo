namespace ConferenceApi.Dtos;

/// <summary>
/// List/read shape. Bilingual labels carried so any UI can render directly.
/// </summary>
public record PayrollListItemDto(
    long Id,
    long? EmployeeId,
    string? EmployeeNameEn,
    string? EmployeeNameAr,
    decimal? Amount,
    int? AllowanceTypeId,
    string? AllowanceLabelEn,
    string? AllowanceLabelAr,
    int? DaysCount,
    string? Justification,
    int? StatusId,
    string? StatusLabelEn,
    string? StatusLabelAr,
    DateTime? PaymentIssueDate,
    long? ConferenceEndRequestId,
    DateTime CreatedAt);

/// <summary>
/// Write shape used by both the legacy and the clean REST endpoints. Mirrors
/// the Payroll schema in openapi-AnnualConference_IS.yaml verbatim — every
/// field present there is present here.
/// </summary>
public record PayrollWriteDto
{
    public long? Id { get; init; }
    public long? EmployeeId { get; init; }
    public decimal? Amount { get; init; }
    public int? AllowanceTypeId { get; init; }
    public int? DaysCount { get; init; }
    public string? Justification { get; init; }
    public int? StatusId { get; init; }
    public DateTime? PaymentIssueDate { get; init; }
    public long? ConferenceEndRequestId { get; init; }
}

/// <summary>
/// Legacy response envelope, matching the Payroll_response shape declared in
/// the OpenAPI spec (an envelope: Success/Message/PayrollId).
/// </summary>
public record PayrollLegacyResponse(bool Success, string Message, long? PayrollId);

namespace ConferenceApi.Data.Entities;

/// <summary>
/// Shape mirrors the openapi-AnnualConference_IS.yaml spec exactly. The legacy
/// REST endpoints accept this entire object as the POST body.
/// </summary>
public class Payroll : Auditable
{
    public long Id { get; set; }
    public long? EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public decimal? Amount { get; set; }
    public int? AllowanceTypeId { get; set; }
    public AllowanceType? AllowanceType { get; set; }
    public int? DaysCount { get; set; }
    public string? Justification { get; set; }
    public int? StatusId { get; set; }
    public PayrollStatus? Status { get; set; }
    public DateTime? PaymentIssueDate { get; set; }
    public long? ConferenceEndRequestId { get; set; }
    public ConferenceEndRequest? ConferenceEndRequest { get; set; }
}

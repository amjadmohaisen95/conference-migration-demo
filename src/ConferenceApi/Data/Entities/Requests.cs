namespace ConferenceApi.Data.Entities;

public class ConferenceParticipationRequest : Auditable
{
    public long Id { get; set; }
    public long? EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public long? ConferenceId { get; set; }
    public Conference? Conference { get; set; }
    public int? StatusId { get; set; }
    public ConferenceRequestStatus? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public long? CountryId { get; set; }
    public string? Justification { get; set; }
}

/// <summary>
/// Note: ConferenceEndRequest does NOT carry audit columns in the source OML.
/// We keep it slim here to match.
/// </summary>
public class ConferenceEndRequest
{
    public long Id { get; set; }
    public long? ConferenceParticipationId { get; set; }
    public ConferenceParticipationRequest? ConferenceParticipation { get; set; }
    public string? Description { get; set; }
    public byte[]? Attachments { get; set; }   // varbinary(max), in-row blob
    public string? Recommendations { get; set; }
    public int? StatusId { get; set; }
    public ConferenceEndRequestStatus? Status { get; set; }
}

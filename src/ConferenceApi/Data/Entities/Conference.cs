namespace ConferenceApi.Data.Entities;

public class Conference : Auditable
{
    public long Id { get; set; }
    public string? NameEn { get; set; }
    public string? NameAr { get; set; }
    public long? CountryId { get; set; }   // FK to (out-of-scope) CountryStateCityData
    public long? CityId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool? IsAnnual { get; set; }
    public string? Description { get; set; }
    public int? StatusId { get; set; }
    public ConferenceStatus? Status { get; set; }

    public ICollection<ConferenceTopic> Topics { get; set; } = new List<ConferenceTopic>();
    public ICollection<ConferenceEmployee> Attendees { get; set; } = new List<ConferenceEmployee>();
    public ICollection<ConferenceDepartment> Departments { get; set; } = new List<ConferenceDepartment>();
    public ICollection<ConferenceOrganizerEntity> Organizers { get; set; } = new List<ConferenceOrganizerEntity>();
}

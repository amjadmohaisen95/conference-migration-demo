namespace ConferenceApi.Data.Entities;

public class OrganizerEntity : Auditable
{
    public long Id { get; set; }
    public string? NameEn { get; set; }
    public string? NameAr { get; set; }
    public long? CountryId { get; set; }
    public long? CityId { get; set; }
    public int? EntityClassificationId { get; set; }
    public EntityClassification? EntityClassification { get; set; }
    public string? CommunicationAddress { get; set; }
    public string? EmailAddress { get; set; }
    public string? PhoneNumber { get; set; }
}

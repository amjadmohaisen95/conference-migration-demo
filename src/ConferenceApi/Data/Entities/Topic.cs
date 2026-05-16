namespace ConferenceApi.Data.Entities;

public class Topic : Auditable
{
    public long Id { get; set; }
    public int? SerialNumber { get; set; }
    public string? Description { get; set; }
}

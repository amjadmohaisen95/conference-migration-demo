namespace ConferenceApi.Data.Entities;

public class Department : Auditable
{
    public long Id { get; set; }
    public string? NameEn { get; set; }
    public string? NameAr { get; set; }

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}

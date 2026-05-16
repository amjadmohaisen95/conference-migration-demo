namespace ConferenceApi.Data.Entities;

/// <summary>
/// Maps to Conference_CS.Employee. In OutSystems Employee.Id is a FK to
/// Users.User.Id (1-1 with the platform user). In Phase 1 we model it as a
/// plain identity column; the link to ASP.NET Identity will be reintroduced
/// when SAML/OIDC is wired in Phase 2.
/// </summary>
public class Employee : Auditable
{
    public long Id { get; set; }
    public string? NameEn { get; set; }
    public string? NameAr { get; set; }
    public string? IdentityId { get; set; }   // national ID / staff number
    public string? JobTitle { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public long? DepartmentId { get; set; }
    public Department? Department { get; set; }
    public DateTime? HireDate { get; set; }   // not in source OML — added for the demo screen
}

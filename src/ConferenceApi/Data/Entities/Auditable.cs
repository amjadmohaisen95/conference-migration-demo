namespace ConferenceApi.Data.Entities;

/// <summary>
/// Shared audit + soft-delete columns. Every Conference_CS transactional
/// entity (except ConferenceEndRequest) carries this column set in the OML.
/// Migration note: CreatedBy/UpdatedBy/DeletedBy are FK to Users.User in
/// OutSystems → will map to AspNetUsers.Id once auth is wired up.
/// </summary>
public abstract class Auditable
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public long? UpdatedBy { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public long? DeletedBy { get; set; }
}

namespace ConferenceApi.Data.Entities;

// Many-to-many join tables. Each one is technically a transactional entity in
// OutSystems (it has Id + audit cols), not a pure association table.

public class ConferenceTopic : Auditable
{
    public long Id { get; set; }
    public long ConferenceId { get; set; }
    public Conference? Conference { get; set; }
    public long TopicId { get; set; }
    public Topic? Topic { get; set; }
}

public class ConferenceDepartment : Auditable
{
    public long Id { get; set; }
    public long ConferenceId { get; set; }
    public Conference? Conference { get; set; }
    public long DepartmentId { get; set; }
    public Department? Department { get; set; }
    public long? AnnualPlanId { get; set; }
    public AnnualPlan? AnnualPlan { get; set; }
}

public class ConferenceEmployee : Auditable
{
    public long Id { get; set; }
    public long ConferenceId { get; set; }
    public Conference? Conference { get; set; }
    public long EmployeeId { get; set; }
    public Employee? Employee { get; set; }
}

public class ConferenceOrganizerEntity : Auditable
{
    public long Id { get; set; }
    public long ConferenceId { get; set; }
    public Conference? Conference { get; set; }
    public long OrganizerEntityId { get; set; }
    public OrganizerEntity? OrganizerEntity { get; set; }
    public int? ContributionTypeId { get; set; }
    public ContributionType? ContributionType { get; set; }
    public int? ContributionRequirementId { get; set; }
    public ContributionRequirement? ContributionRequirement { get; set; }
    public int? MinimumAttendance { get; set; }
    public int? MaximumAttendance { get; set; }
    // Preserving the OutSystems misspelling at the property level would help
    // consumers, but at the column level we map it to the clean name. EF Core
    // attributes below in the DbContext handle the column name.
    public decimal? RegistrationFeeIndividual { get; set; }
    public decimal? RegistrationFeeTotal { get; set; }
}

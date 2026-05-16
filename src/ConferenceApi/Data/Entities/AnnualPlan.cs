namespace ConferenceApi.Data.Entities;

public class AnnualPlan : Auditable
{
    public long Id { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? Goal { get; set; }
    public int? StatusId { get; set; }
    public AnnualPlanStatus? Status { get; set; }
}

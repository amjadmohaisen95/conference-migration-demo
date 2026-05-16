namespace ConferenceApi.Data.Entities;

/// <summary>
/// Static lookup entities, ported from Conference_CS. The OutSystems convention
/// is a typed integer Id with bilingual labels (`Label_EN`/`Label_AR`).
/// All static entities share the same shape: Id, Label, Order, IsActive — plus
/// optional Arabic label when the source carried one.
/// </summary>
public abstract class StaticLookup
{
    public int Id { get; set; }
    public string LabelEn { get; set; } = "";
    public string? LabelAr { get; set; }
    public int Order { get; set; }
    public bool IsActive { get; set; } = true;
}

// 9 static entities, mirroring Conference_CS exactly.
public class AllowanceType : StaticLookup { }
public class ConferenceRequestStatus : StaticLookup { }
public class ConferenceEndRequestStatus : StaticLookup { }
public class AnnualPlanStatus : StaticLookup { }
public class PayrollStatus : StaticLookup { }
public class ContributionType : StaticLookup { }
public class ContributionRequirement : StaticLookup { }
public class EntityClassification : StaticLookup { }
public class ConferenceStatus : StaticLookup { }

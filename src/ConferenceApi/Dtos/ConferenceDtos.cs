namespace ConferenceApi.Dtos;

public record ConferenceListItemDto(
    long Id,
    string DisplayName,
    string NameEn,
    string NameAr,
    DateTime? StartDate,
    DateTime? EndDate,
    int? StatusId,
    string? StatusLabelEn,
    string? StatusLabelAr,
    bool? IsAnnual);

public record ConferenceDetailDto(
    long Id,
    string NameEn,
    string NameAr,
    string? Description,
    DateTime? StartDate,
    DateTime? EndDate,
    bool? IsAnnual,
    int? StatusId,
    string? StatusLabelEn,
    string? StatusLabelAr,
    int AttendeeCount,
    IReadOnlyList<PayrollListItemDto> RelatedPayrolls);

using ConferenceApi.Data;
using ConferenceApi.Dtos;
using ConferenceApi.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace ConferenceApi.Endpoints;

public static class ConferenceEndpoints
{
    public static void MapConferenceEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/conferences").WithTags("Conferences");
        g.MapGet("/", List);
        g.MapGet("/{id:long}", Get);
    }

    private static async Task<Ok<PagedResult<ConferenceListItemDto>>> List(
        ConferenceDbContext db,
        int page = 1,
        int pageSize = 20,
        int? statusId = null,
        string lang = "en",
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var isAr = string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase);

        var q = db.Conferences.AsNoTracking().Include(c => c.Status).Where(c => !c.IsDeleted);
        if (statusId.HasValue) q = q.Where(c => c.StatusId == statusId);

        var total = await q.CountAsync(ct);
        var rows = await q.OrderByDescending(c => c.StartDate)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(c => new
            {
                c.Id, c.NameEn, c.NameAr, c.StartDate, c.EndDate, c.StatusId, c.IsAnnual,
                StEn = c.Status != null ? c.Status.LabelEn : null,
                StAr = c.Status != null ? c.Status.LabelAr : null,
            })
            .ToListAsync(ct);

        var items = rows.Select(r => new ConferenceListItemDto(
            r.Id,
            (isAr ? (r.NameAr ?? r.NameEn) : (r.NameEn ?? r.NameAr)) ?? "",
            r.NameEn ?? "",
            r.NameAr ?? "",
            r.StartDate,
            r.EndDate,
            r.StatusId,
            r.StEn,
            r.StAr,
            r.IsAnnual)).ToList();

        return TypedResults.Ok(new PagedResult<ConferenceListItemDto>(items, total, page, pageSize));
    }

    private static async Task<Results<Ok<ConferenceDetailDto>, NotFound>> Get(
        long id,
        ConferenceDbContext db,
        CancellationToken ct)
    {
        var conf = await db.Conferences.AsNoTracking().Include(c => c.Status)
            .Where(c => c.Id == id && !c.IsDeleted)
            .Select(c => new
            {
                c.Id, c.NameEn, c.NameAr, c.Description, c.StartDate, c.EndDate, c.IsAnnual, c.StatusId,
                StatusEn = c.Status != null ? c.Status.LabelEn : null,
                StatusAr = c.Status != null ? c.Status.LabelAr : null,
            })
            .FirstOrDefaultAsync(ct);
        if (conf is null) return TypedResults.NotFound();

        var attendeeCount = await db.ConferenceEmployees.AsNoTracking()
            .CountAsync(ce => ce.ConferenceId == id && !ce.IsDeleted, ct);

        // Related payrolls. The OutSystems data model links Payroll → ConferenceEndRequest
        // → ConferenceParticipationRequest → Conference. For Phase 1 we don't have end-
        // request seed data, so list all payrolls for any employee who attends this
        // conference — close enough for the demo and matches the "Related Payrolls" intent.
        var attendeeIds = await db.ConferenceEmployees.AsNoTracking()
            .Where(ce => ce.ConferenceId == id && !ce.IsDeleted)
            .Select(ce => ce.EmployeeId).ToListAsync(ct);

        var relatedPayrolls = await db.Payrolls.AsNoTracking()
            .Include(p => p.Employee).Include(p => p.AllowanceType).Include(p => p.Status)
            .Where(p => !p.IsDeleted && p.EmployeeId.HasValue && attendeeIds.Contains(p.EmployeeId.Value))
            .OrderByDescending(p => p.PaymentIssueDate)
            .Take(10)
            .ToListAsync(ct);

        var dto = new ConferenceDetailDto(
            conf.Id,
            conf.NameEn ?? "",
            conf.NameAr ?? "",
            conf.Description,
            conf.StartDate,
            conf.EndDate,
            conf.IsAnnual,
            conf.StatusId,
            conf.StatusEn,
            conf.StatusAr,
            attendeeCount,
            relatedPayrolls.Select(PayrollService.ToDtoPublic).ToList());

        return TypedResults.Ok(dto);
    }
}

using ConferenceApi.Data;
using ConferenceApi.Data.Entities;
using ConferenceApi.Dtos;
using Microsoft.EntityFrameworkCore;

namespace ConferenceApi.Endpoints;

public static class LookupEndpoints
{
    public static void MapLookupEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/allowance-types",       (ConferenceDbContext db, CancellationToken ct) => Fetch<AllowanceType>(db, ct))
           .WithTags("Lookups");
        app.MapGet("/api/payroll-statuses",      (ConferenceDbContext db, CancellationToken ct) => Fetch<PayrollStatus>(db, ct))
           .WithTags("Lookups");
        app.MapGet("/api/conference-statuses",   (ConferenceDbContext db, CancellationToken ct) => Fetch<ConferenceStatus>(db, ct))
           .WithTags("Lookups");
        app.MapGet("/api/conf-request-statuses", (ConferenceDbContext db, CancellationToken ct) => Fetch<ConferenceRequestStatus>(db, ct))
           .WithTags("Lookups");
    }

    private static async Task<IReadOnlyList<LookupDto>> Fetch<T>(ConferenceDbContext db, CancellationToken ct)
        where T : StaticLookup
    {
        return await db.Set<T>().AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Order)
            .Select(x => new LookupDto(x.Id, x.LabelEn, x.LabelAr ?? "", x.Order, x.IsActive))
            .ToListAsync(ct);
    }
}

using ConferenceApi.Data;
using ConferenceApi.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace ConferenceApi.Endpoints;

public static class EmployeeEndpoints
{
    public static void MapEmployeeEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/employees").WithTags("Employees");
        g.MapGet("/", List);
        g.MapGet("/{id:long}", Get);
    }

    private static async Task<Ok<PagedResult<EmployeeListItemDto>>> List(
        ConferenceDbContext db,
        string? search,
        int page = 1,
        int pageSize = 20,
        string sortBy = "Id",
        string sortDir = "asc",
        string lang = "en",
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var isAr = string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase);

        var q = db.Employees.AsNoTracking().Include(e => e.Department).Where(e => !e.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(e =>
                (e.NameEn != null && EF.Functions.Like(e.NameEn, $"%{s}%")) ||
                (e.NameAr != null && EF.Functions.Like(e.NameAr, $"%{s}%")) ||
                (e.JobTitle != null && EF.Functions.Like(e.JobTitle, $"%{s}%")) ||
                (e.Email != null && EF.Functions.Like(e.Email, $"%{s}%")));
        }

        var desc = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);
        q = sortBy?.ToLowerInvariant() switch
        {
            "name" => isAr
                ? (desc ? q.OrderByDescending(e => e.NameAr) : q.OrderBy(e => e.NameAr))
                : (desc ? q.OrderByDescending(e => e.NameEn) : q.OrderBy(e => e.NameEn)),
            "department" => isAr
                ? (desc ? q.OrderByDescending(e => e.Department!.NameAr) : q.OrderBy(e => e.Department!.NameAr))
                : (desc ? q.OrderByDescending(e => e.Department!.NameEn) : q.OrderBy(e => e.Department!.NameEn)),
            "hiredate" => desc ? q.OrderByDescending(e => e.HireDate) : q.OrderBy(e => e.HireDate),
            _ => desc ? q.OrderByDescending(e => e.Id) : q.OrderBy(e => e.Id),
        };

        var total = await q.CountAsync(ct);
        var rows = await q.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(e => new
            {
                e.Id, e.NameEn, e.NameAr, e.JobTitle, e.HireDate, e.Email,
                DeptEn = e.Department != null ? e.Department.NameEn : null,
                DeptAr = e.Department != null ? e.Department.NameAr : null,
            })
            .ToListAsync(ct);

        var items = rows.Select(r => new EmployeeListItemDto(
            r.Id,
            (isAr ? (r.NameAr ?? r.NameEn) : (r.NameEn ?? r.NameAr)) ?? "",
            r.NameEn ?? "",
            r.NameAr ?? "",
            isAr ? (r.DeptAr ?? r.DeptEn) : (r.DeptEn ?? r.DeptAr),
            r.JobTitle,
            r.HireDate,
            r.Email)).ToList();

        return TypedResults.Ok(new PagedResult<EmployeeListItemDto>(items, total, page, pageSize));
    }

    private static async Task<Results<Ok<EmployeeDetailDto>, NotFound>> Get(
        long id,
        ConferenceDbContext db,
        CancellationToken ct)
    {
        var dto = await db.Employees.AsNoTracking().Include(e => e.Department)
            .Where(e => e.Id == id && !e.IsDeleted)
            .Select(e => new EmployeeDetailDto(
                e.Id,
                e.NameEn ?? "",
                e.NameAr ?? "",
                e.JobTitle,
                e.IdentityId,
                e.Email,
                e.PhoneNumber,
                e.DepartmentId,
                e.Department != null ? e.Department.NameEn : null,
                e.Department != null ? e.Department.NameAr : null,
                e.HireDate))
            .FirstOrDefaultAsync(ct);

        return dto is null ? TypedResults.NotFound() : TypedResults.Ok(dto);
    }
}

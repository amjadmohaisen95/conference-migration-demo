using ConferenceApi.Data;
using ConferenceApi.Data.Entities;
using ConferenceApi.Dtos;
using Microsoft.EntityFrameworkCore;

namespace ConferenceApi.Services;

/// <summary>
/// Shared by both the clean REST endpoints (/api/payrolls/*) and the legacy
/// OutSystems-shaped endpoints (/AnnualConference_IS/rest/PAYROLL/*). Both
/// surfaces call the same methods so the contract migration is real.
/// </summary>
public class PayrollService
{
    private readonly ConferenceDbContext _db;
    public PayrollService(ConferenceDbContext db) => _db = db;

    public async Task<PayrollListItemDto?> GetAsync(long id, CancellationToken ct)
    {
        var p = await BasePayrollQuery().FirstOrDefaultAsync(x => x.Id == id, ct);
        return p is null ? null : ToDto(p);
    }

    public async Task<(IReadOnlyList<PayrollListItemDto> Items, int Total)> ListAsync(
        int page, int pageSize, int? statusId, long? employeeId, CancellationToken ct)
    {
        var q = BasePayrollQuery();
        if (statusId.HasValue) q = q.Where(p => p.StatusId == statusId.Value);
        if (employeeId.HasValue) q = q.Where(p => p.EmployeeId == employeeId.Value);
        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(p => p.CreatedAt)
                           .Skip((page - 1) * pageSize)
                           .Take(pageSize)
                           .ToListAsync(ct);
        return (items.Select(ToDto).ToList(), total);
    }

    public async Task<Payroll> CreateAsync(PayrollWriteDto dto, CancellationToken ct)
    {
        var entity = new Payroll
        {
            EmployeeId = dto.EmployeeId,
            Amount = dto.Amount,
            AllowanceTypeId = dto.AllowanceTypeId,
            DaysCount = dto.DaysCount,
            Justification = dto.Justification,
            StatusId = dto.StatusId ?? 1, // UnderReview
            PaymentIssueDate = dto.PaymentIssueDate,
            ConferenceEndRequestId = dto.ConferenceEndRequestId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        _db.Payrolls.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task<bool> UpdateAsync(long id, PayrollWriteDto dto, CancellationToken ct)
    {
        var entity = await _db.Payrolls.FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, ct);
        if (entity is null) return false;
        entity.EmployeeId = dto.EmployeeId ?? entity.EmployeeId;
        entity.Amount = dto.Amount ?? entity.Amount;
        entity.AllowanceTypeId = dto.AllowanceTypeId ?? entity.AllowanceTypeId;
        entity.DaysCount = dto.DaysCount ?? entity.DaysCount;
        entity.Justification = dto.Justification ?? entity.Justification;
        entity.StatusId = dto.StatusId ?? entity.StatusId;
        entity.PaymentIssueDate = dto.PaymentIssueDate ?? entity.PaymentIssueDate;
        entity.ConferenceEndRequestId = dto.ConferenceEndRequestId ?? entity.ConferenceEndRequestId;
        entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> SoftDeleteAsync(long id, CancellationToken ct)
    {
        var entity = await _db.Payrolls.FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, ct);
        if (entity is null) return false;
        entity.IsDeleted = true;
        entity.DeletedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public static (bool Ok, IDictionary<string, string[]>? Errors) Validate(PayrollWriteDto dto, bool isCreate)
    {
        var e = new Dictionary<string, string[]>();
        if (!dto.EmployeeId.HasValue || dto.EmployeeId <= 0)
            e[nameof(dto.EmployeeId)] = new[] { "EmployeeId is required." };
        if (!dto.Amount.HasValue || dto.Amount <= 0)
            e[nameof(dto.Amount)] = new[] { "Amount must be greater than 0." };
        if (!dto.AllowanceTypeId.HasValue)
            e[nameof(dto.AllowanceTypeId)] = new[] { "AllowanceTypeId is required." };
        if (!dto.StatusId.HasValue && isCreate)
            e[nameof(dto.StatusId)] = new[] { "StatusId is required for a new payroll." };
        return e.Count == 0 ? (true, null) : (false, e);
    }

    private IQueryable<Payroll> BasePayrollQuery() =>
        _db.Payrolls.AsNoTracking()
            .Include(p => p.Employee)
            .Include(p => p.AllowanceType)
            .Include(p => p.Status)
            .Where(p => !p.IsDeleted);

    private static PayrollListItemDto ToDto(Payroll p) => new(
        p.Id,
        p.EmployeeId,
        p.Employee?.NameEn,
        p.Employee?.NameAr,
        p.Amount,
        p.AllowanceTypeId,
        p.AllowanceType?.LabelEn,
        p.AllowanceType?.LabelAr,
        p.DaysCount,
        p.Justification,
        p.StatusId,
        p.Status?.LabelEn,
        p.Status?.LabelAr,
        p.PaymentIssueDate,
        p.ConferenceEndRequestId,
        p.CreatedAt);

    public static PayrollListItemDto ToDtoPublic(Payroll p) => ToDto(p);
}

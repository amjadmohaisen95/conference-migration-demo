using ConferenceApi.Dtos;
using ConferenceApi.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ConferenceApi.Endpoints;

/// <summary>
/// Legacy endpoints preserved verbatim from openapi-AnnualConference_IS.yaml.
/// Both routes are POST (per the source OML — HTTPMethod="2") and call the
/// same <see cref="PayrollService"/> as the clean REST endpoints, so the
/// contract migration is a true facade with one source of truth.
/// </summary>
public static class PayrollLegacyEndpoints
{
    public static void MapPayrollLegacyEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/AnnualConference_IS/rest/PAYROLL").WithTags("Payrolls (legacy OutSystems)");
        g.MapPost("/createPayroll", CreateLegacy);
        g.MapPost("/updatePayroll", UpdateLegacy);
    }

    private static async Task<Results<Ok<PayrollLegacyResponse>, BadRequest<PayrollLegacyResponse>>> CreateLegacy(
        PayrollWriteDto body, PayrollService svc, CancellationToken ct)
    {
        var (ok, errors) = PayrollService.Validate(body, isCreate: true);
        if (!ok)
        {
            var msg = string.Join("; ", errors!.SelectMany(kv => kv.Value.Select(v => $"{kv.Key}: {v}")));
            return TypedResults.BadRequest(new PayrollLegacyResponse(false, msg, null));
        }
        var entity = await svc.CreateAsync(body, ct);
        return TypedResults.Ok(new PayrollLegacyResponse(true, "Payroll created successfully.", entity.Id));
    }

    private static async Task<Results<Ok<PayrollLegacyResponse>, BadRequest<PayrollLegacyResponse>>> UpdateLegacy(
        PayrollWriteDto body, PayrollService svc, CancellationToken ct)
    {
        if (!body.Id.HasValue || body.Id <= 0)
            return TypedResults.BadRequest(new PayrollLegacyResponse(false, "Id is required for updatePayroll.", null));

        var (ok, errors) = PayrollService.Validate(body, isCreate: false);
        if (!ok)
        {
            var msg = string.Join("; ", errors!.SelectMany(kv => kv.Value.Select(v => $"{kv.Key}: {v}")));
            return TypedResults.BadRequest(new PayrollLegacyResponse(false, msg, body.Id));
        }
        var updated = await svc.UpdateAsync(body.Id.Value, body, ct);
        return updated
            ? TypedResults.Ok(new PayrollLegacyResponse(true, "Payroll updated successfully.", body.Id))
            : TypedResults.BadRequest(new PayrollLegacyResponse(false, $"Payroll {body.Id} not found.", body.Id));
    }
}

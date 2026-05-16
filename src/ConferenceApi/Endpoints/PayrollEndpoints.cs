using ConferenceApi.Dtos;
using ConferenceApi.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ConferenceApi.Endpoints;

public static class PayrollEndpoints
{
    public static void MapPayrollEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/payrolls").WithTags("Payrolls (clean REST)");
        g.MapGet("/", List);
        g.MapGet("/{id:long}", Get);
        g.MapPost("/", Create);
        g.MapPut("/{id:long}", Update);
        g.MapDelete("/{id:long}", Delete);
    }

    private static async Task<Ok<PagedResult<PayrollListItemDto>>> List(
        PayrollService svc,
        int? statusId = null,
        long? employeeId = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var (items, total) = await svc.ListAsync(page, pageSize, statusId, employeeId, ct);
        return TypedResults.Ok(new PagedResult<PayrollListItemDto>(items, total, page, pageSize));
    }

    private static async Task<Results<Ok<PayrollListItemDto>, NotFound>> Get(
        long id, PayrollService svc, CancellationToken ct)
    {
        var dto = await svc.GetAsync(id, ct);
        return dto is null ? TypedResults.NotFound() : TypedResults.Ok(dto);
    }

    private static async Task<Results<Created<PayrollListItemDto>, ValidationProblem>> Create(
        PayrollWriteDto dto, PayrollService svc, CancellationToken ct)
    {
        var (ok, errors) = PayrollService.Validate(dto, isCreate: true);
        if (!ok) return TypedResults.ValidationProblem(errors!);

        var entity = await svc.CreateAsync(dto, ct);
        var read = await svc.GetAsync(entity.Id, ct);
        return TypedResults.Created($"/api/payrolls/{entity.Id}", read!);
    }

    private static async Task<Results<NoContent, NotFound, ValidationProblem>> Update(
        long id, PayrollWriteDto dto, PayrollService svc, CancellationToken ct)
    {
        var (ok, errors) = PayrollService.Validate(dto, isCreate: false);
        if (!ok) return TypedResults.ValidationProblem(errors!);
        return await svc.UpdateAsync(id, dto, ct)
            ? TypedResults.NoContent()
            : TypedResults.NotFound();
    }

    private static async Task<Results<NoContent, NotFound>> Delete(
        long id, PayrollService svc, CancellationToken ct)
    {
        return await svc.SoftDeleteAsync(id, ct)
            ? TypedResults.NoContent()
            : TypedResults.NotFound();
    }
}

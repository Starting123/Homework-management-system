using Outlier.Application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Common.Mvc;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;
using Codehard.Functional;
using FluentValidation;
using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Common.Extensions;
using Outlier.Application.Entities.ValueObjects;
using Microsoft.AspNetCore.Authorization;

namespace Outlier.Application.Features.Receipt;

public partial class ReceiptManagementController
{
    [HttpGet]
    [AllowAnonymous]
    public async ValueTask<IActionResult> GetListAsync(
        [FromQuery] GetListParam param,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new GetListQuery(
                param.Page,
                param.Size,
                param.Status,
                param.DateFrom,
                param.DateTo,
                param.Name,
                string.IsNullOrEmpty(param.Tel) ? null : Tel.From(param.Tel)),
            cancellationToken);

        return this.Ok(result);
    }
}

public record GetListParam(
    int Page,
    int Size,
    DateOnly DateFrom,
    DateOnly DateTo,
    ReceiptStatus? Status,
    string? Name,
    string? Tel);

public class GetReceiptListParamValidator : AbstractValidator<GetListParam>
{
    public GetReceiptListParamValidator()
    {
        RuleFor(r => r.Page)
            .NotNull()
            .NotEmpty()
            .InclusiveBetween(1, int.MaxValue);

        RuleFor(r => r.Size)
            .NotNull()
            .NotEmpty()
            .InclusiveBetween(1, 100);
    }
}

public record GetListQueryResponse(
    Guid Id,
    ReceiptStatus Status,
    string? LineDisplayName,
    string? FirstName,
    string? LastName,
    string? Tel,
    DateTimeOffset CreatedAt,
    string StoreName);

public record GetListQuery(
    int Page,
    int Size,
    ReceiptStatus? Status,
    DateOnly DateFrom,
    DateOnly DateTo,
    string? Name,
    Tel? Tel)
    : IRequest<PaginatedQueryResult<GetListQueryResponse>>;

internal sealed class GetListHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<GetListQuery, PaginatedQueryResult<GetListQueryResponse>>
{
    public async Task<PaginatedQueryResult<GetListQueryResponse>> Handle(
            GetListQuery query,
            CancellationToken cancellationToken)
    {
        var receiptQuery =
            dbContext.Receipt
                    .AsNoTracking()
                    .Include(r => r.User)
                    .WhereIfTrue(
                        query.Status != null,
                        r => r.Status == query.Status)
                    .WhereIfTrue(
                        query.Name != null,
                        r => EF.Functions.Like(r.User.LineDisplayName, $"%{query.Name}%")
                        || EF.Functions.Like(r.User.FirstName, $"%{query.Name}%")
                        || EF.Functions.Like(r.User.LastName, $"%{query.Name}%"))
                    .WhereIfTrue(
                        query.Tel.HasValue,
                        r => r.User.Tel == query.Tel)
                    .Where(r =>
                        DateOnly.FromDateTime(r.AuditInfo.CreatedAt.Date) >= query.DateFrom
                        && DateOnly.FromDateTime(r.AuditInfo.CreatedAt.Date) <= query.DateTo)
                    .Where(r => r.User.LineDisplayName != null)
                    .OrderBy(r => r.AuditInfo.CreatedAt)
                    .AsQueryable();

        var paginatedList =
            await PaginatedList<Entities.Receipt>.CreateAsync(
                receiptQuery,
                query.Page,
                query.Size,
                cancellationToken);

        return paginatedList.ToResult(pl =>
            new GetListQueryResponse(
                pl.Id.Value,
                pl.Status,
                pl.User.LineDisplayName,
                pl.User.FirstName,
                pl.User.LastName,
                pl.User.Tel?.Value.ToString() ?? "",
                pl.AuditInfo.CreatedAt,
                pl.Store.Name));
    }
}
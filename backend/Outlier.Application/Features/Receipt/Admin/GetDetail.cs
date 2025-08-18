using Outlier.Application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;
using Microsoft.AspNetCore.Authorization;

namespace Outlier.Application.Features.Receipt;

public partial class ReceiptManagementController
{
    [HttpGet("{receiptId:guid}")]
    [AllowAnonymous]
    public async ValueTask<IActionResult> GetDetailAsync(
        Guid receiptId,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new GetDetailQuery(ReceiptId.From(receiptId)),
            cancellationToken);

        return result switch
        {
            GetDetailQueryResult.Success success => this.Ok(success.Response),
            GetDetailQueryResult.NotFound => this.NotFound(),
            GetDetailQueryResult.Failure failure => this.BadRequest(failure.Message),
            _ => throw new NotSupportedException(),
        };
    }
}

public record GetDetailProductQueryResponse(
    Guid Id,
    Guid ProductId,
    int Quantity,
    decimal UnitPrice,
    decimal Total,
    decimal? Discount,
    decimal NetTotal,
    Guid UOMId,
    string? Remark);

public record GetDetailQueryResponse(
    Guid Id,
    string? FirstName,
    string? LastName,
    string Tel,
    DateTimeOffset CreatedAt,
    int? Points,
    Guid StoreId,
    string? ReceiptNo,
    ReceiptStatus Status,
    DateOnly? Date,
    Guid? RemarkId,
    string? OtherRemark,
    IEnumerable<string> Images,
    IEnumerable<GetDetailProductQueryResponse> Products);

public record GetDetailQueryResult
{
    public record Success(GetDetailQueryResponse Response) : GetDetailQueryResult;

    public record NotFound() : GetDetailQueryResult;

    public record Failure(string Message) : GetDetailQueryResult;
}

public record GetDetailQuery(ReceiptId ReceiptId)
    : IRequest<GetDetailQueryResult>;

internal sealed class GetDetailHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<GetDetailQuery, GetDetailQueryResult>
{
    public async Task<GetDetailQueryResult> Handle(
            GetDetailQuery query,
            CancellationToken cancellationToken)
    {
        var receipt =
            await dbContext.Receipt
                           .SingleOrDefaultAsync(r =>
                                r.Id == query.ReceiptId,
                                cancellationToken);

        if (receipt is null)
        {
            return new GetDetailQueryResult.NotFound();
        }

        return new GetDetailQueryResult.Success(
            new GetDetailQueryResponse(
                receipt.Id.Value,
                receipt.User.FirstName,
                receipt.User.LastName,
                receipt.User.Tel.Value.ToString()!,
                receipt.AuditInfo.CreatedAt,
                receipt.Points,
                receipt.StoreId.Value,
                receipt.ReceiptNo,
                receipt.Status,
                receipt.Date is null ? DateOnly.FromDateTime(receipt.AuditInfo.CreatedAt.DateTime) : receipt.Date,
                receipt.RemarkId?.Value ?? null,
                receipt.OtherRemark,
                receipt.ReceiptImage.Map(i => i.FileName),
                receipt.ReceiptProduct.Map(p =>
                    new GetDetailProductQueryResponse(
                        p.Id.Value,
                        p.ProductId.Value,
                        p.Quantity,
                        p.UnitPrice,
                        p.Total,
                        p.Discount,
                        p.NetTotal,
                        p.UOMId.Value,
                        p.Remark))
                ));
    }
}
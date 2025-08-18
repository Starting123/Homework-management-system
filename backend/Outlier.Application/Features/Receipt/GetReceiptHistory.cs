using Outlier.Application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;

namespace Outlier.Application.Features.Receipt;

public partial class ReceiptController
{
    [HttpGet("history")]
    public async ValueTask<IActionResult> GetReceiptHistoryAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(
            new GetReceiptHistoryQuery(
                Entities.UserId.From(Guid.Parse(this.UserId!.Value))),
            cancellationToken);

        return result switch
        {
            GetReceiptHistoryQueryResult.Success success => Ok(success.Data),
            GetReceiptHistoryQueryResult.NotFound => NotFound(),
            _ => throw new NotSupportedException(),
        };
    }
}

public record GetReceiptHistoryQueryResult
{
    public sealed record Success(dynamic Data) : GetReceiptHistoryQueryResult;

    public sealed record NotFound() : GetReceiptHistoryQueryResult;
}

public sealed record GetReceiptHistoryQuery(UserId UserId)
    : IRequest<GetReceiptHistoryQueryResult>;

internal sealed class GetReceiptHistoryHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<GetReceiptHistoryQuery, GetReceiptHistoryQueryResult>
{
    public async Task<GetReceiptHistoryQueryResult> Handle(
            GetReceiptHistoryQuery query,
            CancellationToken cancellationToken)
    {
        var receipts =
            await dbContext.Receipt
                           .Include(auditInfoEntity => auditInfoEntity.AuditInfo)
                           .Include(r => r.Remark)
                           .Where(r => r.UserId == query.UserId)
                           .OrderByDescending(r => r.AuditInfo.CreatedAt)
                           .ToListAsync(cancellationToken);

        if (receipts is null)
        {
            return new GetReceiptHistoryQueryResult.NotFound();
        }

        return
            new GetReceiptHistoryQueryResult.Success(
                receipts.Map(r => new
                {
                    Id = r.Id.Value,
                    Date = r.AuditInfo.CreatedAt,
                    ReceiptNo = r.ReceiptNo,
                    StoreName = r.Store.Name,
                    Status = r.Status,
                    Remark = r.Remark is not null ? r.Remark.Name : null, // TODO: Remark is possibly null why type is not nullable?
                    Points = r.Points
                }));
    }
}
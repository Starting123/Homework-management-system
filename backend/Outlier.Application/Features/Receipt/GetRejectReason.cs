using Outlier.Application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;

namespace Outlier.Application.Features.Receipt;

public partial class ReceiptController
{
    [HttpGet("rejectreason/{id:guid}")]
    public async ValueTask<IActionResult> GetRejectReasonAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(
            new GetRejectReasonQuery(
                ReceiptId.From(id)),
            cancellationToken);

        return result switch
        {
            GetRejectReasonQueryResult.Success success => this.Ok(success.Response),
            GetRejectReasonQueryResult.NotFound => this.NotFound(),
            GetRejectReasonQueryResult.Failure failure => this.BadRequest(failure.Message),
            _ => throw new NotSupportedException(),
        };
    }
}

public record GetRejectReasonQueryResponse(
    Guid ReceiptId,
    string Remark,
    string? OtherRemark,
    IEnumerable<string> Images);

public record GetRejectReasonQueryResult
{
    public sealed record Success(GetRejectReasonQueryResponse Response) : GetRejectReasonQueryResult;

    public sealed record NotFound() : GetRejectReasonQueryResult;

    public record Failure(string Message) : GetRejectReasonQueryResult;
}

public sealed record GetRejectReasonQuery(ReceiptId Id)
    : IRequest<GetRejectReasonQueryResult>;

internal sealed class GetRejectReasonHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<GetRejectReasonQuery, GetRejectReasonQueryResult>
{
    public async Task<GetRejectReasonQueryResult> Handle(
            GetRejectReasonQuery query,
            CancellationToken cancellationToken)
    {
        var receipt =
            await dbContext.Receipt
                           .SingleOrDefaultAsync(r => 
                                r.Id == query.Id
                                && r.Status == ReceiptStatus.Reject
                                , cancellationToken);

        if (receipt is null)
        {
            return new GetRejectReasonQueryResult.NotFound();
        }

        return new GetRejectReasonQueryResult.Success(
            new GetRejectReasonQueryResponse(
                receipt.Id.Value,
                receipt.Remark.Name,
                receipt.OtherRemark,
                receipt.ReceiptImage.Map(i => i.FileName)));
    }
}
using Outlier.Application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;

namespace Outlier.Application.Features.Receipt;

public partial class ReceiptController
{
    [HttpGet("{receiptId:guid}")]
    public async ValueTask<IActionResult> GetReceiptDetailAsync(
        Guid receiptId,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(
            new GetReceiptDetailQuery(
                ReceiptId.From(receiptId)),
            cancellationToken);

        return result switch
        {
            GetReceiptDetailQueryResult.Success success => Ok(success.Data),
            GetReceiptDetailQueryResult.NotFound => NotFound(),
            _ => throw new NotSupportedException(),
        };
    }
}

public record GetReceiptDetailQueryResult
{
    public sealed record Success(dynamic Data) : GetReceiptDetailQueryResult;

    public sealed record NotFound() : GetReceiptDetailQueryResult;
}

public sealed record GetReceiptDetailQuery(
    ReceiptId Id)
    : IRequest<GetReceiptDetailQueryResult>;

internal sealed class GetReceiptDetailHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<GetReceiptDetailQuery, GetReceiptDetailQueryResult>
{
    public async Task<GetReceiptDetailQueryResult> Handle(
            GetReceiptDetailQuery query,
            CancellationToken cancellationToken)
    {
        var receipt =
            await dbContext.Receipt
                           .SingleOrDefaultAsync(r => r.Id == query.Id, cancellationToken);

        if (receipt is null)
        {
            return new GetReceiptDetailQueryResult.NotFound();
        }

        return new GetReceiptDetailQueryResult.Success(
            new
            {
                Id = receipt.Id.Value,
                Images = receipt.ReceiptImage.Map(i => new { Id = i.Id.Value, i.FileName }),
                StoreId = receipt.StoreId.Value,
                receipt.Status,
            });
    }
}
using Outlier.Application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LanguageExt;

namespace Outlier.Application.Features.Master;

public partial class MasterController
{
    [HttpGet("store")]
    public async ValueTask<IActionResult> GetStoreAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new GetStoreQuery(),
            cancellationToken);

        return result switch
        {
            GetStoreQueryResult.Success success => this.Ok(success.Data),
            _ => throw new NotSupportedException(),
        };
    }
}

public record GetStoreQueryResult
{
    public sealed record Success(dynamic Data) : GetStoreQueryResult;
}

public sealed record GetStoreQuery()
    : IRequest<GetStoreQueryResult>;

internal sealed class GetStoreHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<GetStoreQuery, GetStoreQueryResult>
{
    public async Task<GetStoreQueryResult> Handle(
            GetStoreQuery query,
            CancellationToken cancellationToken)
    {
        var stores =
            await dbContext.Store
                           .OrderBy(s => s.Sequence)
                           .Select(s => new
                           {
                               Label = s.Name,
                               Value = s.Id.Value,
                           })
                           .ToListAsync(cancellationToken);

        return new GetStoreQueryResult.Success(stores);
    }
}
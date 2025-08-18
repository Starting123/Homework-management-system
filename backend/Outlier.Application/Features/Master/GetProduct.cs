using Outlier.Application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LanguageExt;
using Outlier.Application.Common.Enumerations;

namespace Outlier.Application.Features.Master;

public partial class MasterController
{
    [HttpGet("product")]
    public async ValueTask<IActionResult> GetProductAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new GetProductQuery(),
            cancellationToken);

        return result switch
        {
            GetProductQueryResult.Success success => this.Ok(success.Data),
            _ => throw new NotSupportedException(),
        };
    }
}

public record GetProductQueryResult
{
    public sealed record Success(dynamic Data) : GetProductQueryResult;
}

public sealed record GetProductQuery()
    : IRequest<GetProductQueryResult>;

internal sealed class GetProductHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<GetProductQuery, GetProductQueryResult>
{
    public async Task<GetProductQueryResult> Handle(
            GetProductQuery query,
            CancellationToken cancellationToken)
    {
        var products =
            await dbContext.Product
                           .AsNoTracking()
                           .Where(p => p.Status == Status.Active)
                           .OrderBy(p => p.No)
                           .Select(p => new
                           {
                               Label = p.Name,
                               Value = p.Id.Value,
                           })
                           .ToListAsync(cancellationToken);

        return new GetProductQueryResult.Success(products);
    }
}
using Outlier.Application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LanguageExt;
using Microsoft.AspNetCore.Authorization;
using Outlier.Application.Common.Enumerations;

namespace Outlier.Application.Features.Master;

public partial class MasterController
{
    [HttpGet("uom")]
    public async ValueTask<IActionResult> GetUOMAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new GetUOMQuery(),
            cancellationToken);

        return result switch
        {
            GetUOMQueryResult.Success success => this.Ok(success.Data),
            _ => throw new NotSupportedException(),
        };
    }
}

public record GetUOMQueryResult
{
    public sealed record Success(dynamic Data) : GetUOMQueryResult;
}

public sealed record GetUOMQuery()
    : IRequest<GetUOMQueryResult>;

internal sealed class GetUOMHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<GetUOMQuery, GetUOMQueryResult>
{
    public async Task<GetUOMQueryResult> Handle(
            GetUOMQuery query,
            CancellationToken cancellationToken)
    {
        var uoms =
            await dbContext.UOM
                           .AsNoTracking()
                           .Where(p => p.Status == Status.Active)
                           .OrderBy(p => p.No)
                           .Select(p => new
                           {
                               Label = p.Name,
                               Value = p.Id.Value,
                           })
                           .ToListAsync(cancellationToken);

        return new GetUOMQueryResult.Success(uoms);
    }
}
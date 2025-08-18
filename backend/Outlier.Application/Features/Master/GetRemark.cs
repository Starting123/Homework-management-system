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
    [HttpGet("remarks")]
    public async ValueTask<IActionResult> GetRemarkAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new GetRemarkQuery(),
            cancellationToken);

        return result switch
        {
            GetRemarkQueryResult.Success success => this.Ok(success.Data),
            _ => throw new NotSupportedException(),
        };
    }
}

public record GetRemarkQueryResult
{
    public sealed record Success(dynamic Data) : GetRemarkQueryResult;
}

public sealed record GetRemarkQuery()
    : IRequest<GetRemarkQueryResult>;

internal sealed class GetRemarkHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<GetRemarkQuery, GetRemarkQueryResult>
{
    public async Task<GetRemarkQueryResult> Handle(
            GetRemarkQuery query,
            CancellationToken cancellationToken)
    {
        var remarks =
            await dbContext.Remark
                           .AsNoTracking()
                           .Where(p => p.Status == Status.Active)
                           .OrderBy(p => p.No)
                           .Select(p => new
                           {
                               Label = p.Name,
                               Value = p.Id.Value,
                           })
                           .ToListAsync(cancellationToken);

        return new GetRemarkQueryResult.Success(remarks);
    }
}
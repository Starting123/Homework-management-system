using Outlier.Application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LanguageExt;
using Outlier.Application.Entities;

namespace Outlier.Application.Features.Master;

public partial class MasterController
{
    [HttpGet("district")]
    public async ValueTask<IActionResult> GetDistrictAsync(
        [FromQuery] GetDistrictParam param,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new GetDistrictQuery(ProvinceId.From(param.ProvinceId)),
            cancellationToken);

        return result switch
        {
            GetDistrictQueryResult.Success success => this.Ok(success.Data),
            _ => throw new NotSupportedException(),
        };
    }
}

public sealed record GetDistrictParam(Guid ProvinceId);

public record GetDistrictQueryResult
{
    public sealed record Success(dynamic Data) : GetDistrictQueryResult;
}

public sealed record GetDistrictQuery(ProvinceId ProvinceId)
    : IRequest<GetDistrictQueryResult>;

internal sealed class GetDistrictHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<GetDistrictQuery, GetDistrictQueryResult>
{
    public async Task<GetDistrictQueryResult> Handle(
            GetDistrictQuery query,
            CancellationToken cancellationToken)
    {
        var districts =
            await dbContext.District
                           .AsNoTracking()
                           .Where(d => d.ProvinceId == query.ProvinceId)
                           .OrderBy(d => d.NameTh.Replace("เ", string.Empty).Replace("แ", string.Empty))
                           .Select(d => new
                           {
                               Label = d.NameTh,
                               Value = d.Id.Value,
                           })
                           .ToListAsync(cancellationToken);

        return new GetDistrictQueryResult.Success(districts);
    }
}
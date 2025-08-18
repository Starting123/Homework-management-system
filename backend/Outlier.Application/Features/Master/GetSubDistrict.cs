using Outlier.Application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LanguageExt;
using Outlier.Application.Entities;

namespace Outlier.Application.Features.Master;

public partial class MasterController
{
    [HttpGet("subdistrict")]
    public async ValueTask<IActionResult> GetSubDistrictAsync(
        [FromQuery] GetSubDistrictParam param,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new GetSubDistrictQuery(DistrictId.From(param.DistrictId)),
            cancellationToken);

        return result switch
        {
            GetSubDistrictQueryResult.Success success => this.Ok(success.Data),
            _ => throw new NotSupportedException(),
        };
    }
}

public sealed record GetSubDistrictParam(Guid DistrictId);

public record GetSubDistrictQueryResult
{
    public sealed record Success(dynamic Data) : GetSubDistrictQueryResult;
}

public sealed record GetSubDistrictQuery(DistrictId DistrictId)
    : IRequest<GetSubDistrictQueryResult>;

internal sealed class GetSubDistrictHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<GetSubDistrictQuery, GetSubDistrictQueryResult>
{
    public async Task<GetSubDistrictQueryResult> Handle(
            GetSubDistrictQuery query,
            CancellationToken cancellationToken)
    {
        var subDistricts =
            await dbContext.SubDistrict
                           .AsNoTracking()
                           .Where(sd => sd.DistrictId == query.DistrictId)
                           .OrderBy(sd => sd.NameTh.Replace("เ", string.Empty).Replace("แ", string.Empty))
                           .Select(sd => new
                           {
                               Label = sd.NameTh,
                               Value = sd.Id.Value,
                               Params = new { ZipCode = sd.ZipCode.Value },
                           })
                           .ToListAsync(cancellationToken);

        return new GetSubDistrictQueryResult.Success(subDistricts);
    }
}
using Outlier.Application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LanguageExt;

namespace Outlier.Application.Features.Master;

public partial class MasterController
{
    [HttpGet("province")]
    public async ValueTask<IActionResult> GetProvinceAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new GetProvinceQuery(),
            cancellationToken);

        return result switch
        {
            GetProvinceQueryResult.Success success => this.Ok(success.Data),
            _ => throw new NotSupportedException(),
        };
    }
}

public record GetProvinceQueryResult
{
    public sealed record Success(dynamic Data) : GetProvinceQueryResult;
}

public sealed record GetProvinceQuery()
    : IRequest<GetProvinceQueryResult>;

internal sealed class GetProvinceHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<GetProvinceQuery, GetProvinceQueryResult>
{
    public async Task<GetProvinceQueryResult> Handle(
            GetProvinceQuery query,
            CancellationToken cancellationToken)
    {
        var provinces =
            await dbContext.Province
                           .AsNoTracking()
                           .OrderBy(p => p.NameTh.Replace("เ", string.Empty).Replace("แ", string.Empty))
                           .Select(p => new
                           {
                               Label = p.NameTh,
                               Value = p.Id.Value,
                           })
                           .ToListAsync(cancellationToken);

        return new GetProvinceQueryResult.Success(provinces);
    }
}
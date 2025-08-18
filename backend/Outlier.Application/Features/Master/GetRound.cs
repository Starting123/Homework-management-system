using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Infrastructure;

namespace Outlier.Application.Features.Master;


public partial class MasterController
{
    [AllowAnonymous]
    [HttpGet("activity")]
    public async ValueTask<IActionResult> GetActivityTimeAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new GetActivityTimeCommand(),
            cancellationToken);

        return result switch
        {
            GetActivityTimeResult.Success success => this.Ok(success.Response),
            _ => throw new NotSupportedException(),
        };
    }

}

public record GetActivityTimeRequest();

public record GetActivityTimeResponse(
    bool StartPlatForm,
    bool EndPlatForm);

public record GetActivityTimeResult
{
    public record Success(GetActivityTimeResponse Response) : GetActivityTimeResult;
}

public record GetActivityTimeCommand() : IRequest<GetActivityTimeResult>;

internal sealed class GetActivityTimeHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<GetActivityTimeCommand, GetActivityTimeResult>
{
    public async Task<GetActivityTimeResult> Handle(
        GetActivityTimeCommand request,
        CancellationToken cancellationToken)
    {
        var activityTimes = await dbContext.Rounds
                            .AsNoTracking()
                            .ToListAsync(cancellationToken);

        var now = DateTime.UtcNow;

        var startPlatForm = activityTimes.Any(at =>
            string.Equals(at.RoundName, "StartPlatForm", StringComparison.OrdinalIgnoreCase)
            && at.StartDate <= now && at.EndDate >= now);

        var endPlatForm = activityTimes.Any(at =>
            string.Equals(at.RoundName, "EndPlatForm", StringComparison.OrdinalIgnoreCase)
            && at.StartDate <= now && at.EndDate >= now);

        var response = new GetActivityTimeResponse(
            StartPlatForm: startPlatForm,
            EndPlatForm: endPlatForm);

        return new GetActivityTimeResult.Success(response);
    }
}
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using homework.application.Infrastructure;

namespace homework.application.Features.Master;

public partial class MasterController
{
    [HttpGet("subjects")]
    public async ValueTask<IActionResult> GetSubjects(
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new GetSubjectsQuery(),
            cancellationToken);

        return result switch
        {
            GetSubjectsResult.Success success => Ok(success.Subjects),
            _ => StatusCode(500, "Unexpected error occurred.")
        };
    }
}

public record GetSubjectsResponse(
    Guid Value,
    string Label
);

public record GetSubjectsResult
{
    public record Success(IEnumerable<GetSubjectsResponse> Subjects) : GetSubjectsResult;
}

public record GetSubjectsQuery : IRequest<GetSubjectsResult>;

internal sealed class GetSubjectsQueryHandler(ApplicationDbContext dbContext)
    : IRequestHandler<GetSubjectsQuery, GetSubjectsResult>
{
    public async Task<GetSubjectsResult> Handle(
        GetSubjectsQuery request,
        CancellationToken cancellationToken)
    {
        var subjects = await dbContext.Subjects
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new GetSubjectsResponse(s.Id, s.Name))
            .ToListAsync(cancellationToken);

        return new GetSubjectsResult.Success(subjects);
    }
}

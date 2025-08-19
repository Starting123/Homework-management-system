using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using homework.application.Infrastructure;
using homework.application.Entities;
using homework.application.Common;

namespace homework.application.Features.HomeWork;

public partial class HomeWorkController
{
    [HttpGet]
    public async ValueTask<IActionResult> GetList(
        [FromQuery] Guid? subjectId = null,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new GetHomeWorkListCommand(subjectId),
            cancellationToken);

        return result switch
        {
            GetHomeWorkListResult.Success success => Ok(success.HomeWorks),
            GetHomeWorkListResult.SubjectNotFound => NotFound("Subject not found"),
            _ => StatusCode(500, "Unexpected error occurred.")
        };
    }
}

public record GetHomeWorkListRequest(
    Guid? SubjectId
);

public record GetHomeWorkListResponse(
    Guid Id,
    string Name,
    int Sequence,
    Guid SubjectId,
    string? Description,
    bool IsUploadMp3,
    bool IsUploadImage,
    bool IsUploadVideo,
    bool IsAnswer,
    bool IsChoice,
    List<GetHomeWorkChoiceResponse>? Choices,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    string SubjectName
);

public record GetHomeWorkChoiceResponse(
    Guid Id,
    int Sequence,
    string Name
);

public record GetHomeWorkListResult
{
    public record Success(List<GetHomeWorkListResponse> HomeWorks) : GetHomeWorkListResult;
    public record SubjectNotFound : GetHomeWorkListResult;
}

public record GetHomeWorkListCommand(
    Guid? SubjectId
) : IRequest<GetHomeWorkListResult>;

internal sealed class GetHomeWorkListCommandHandler(ApplicationDbContext dbContext)
    : IRequestHandler<GetHomeWorkListCommand, GetHomeWorkListResult>
{
    public async Task<GetHomeWorkListResult> Handle(
        GetHomeWorkListCommand request,
        CancellationToken cancellationToken)
    {
        // If subjectId is provided, check if it exists
        if (request.SubjectId.HasValue)
        {
            var subjectExists = await dbContext.Subjects
                .AnyAsync(s => s.Id == request.SubjectId.Value && s.IsActive, cancellationToken);
            
            if (!subjectExists)
            {
                return new GetHomeWorkListResult.SubjectNotFound();
            }
        }

        // Build query
        var query = dbContext.HomeWorks
            .Include(hw => hw.Subject)
            .Include(hw => hw.Choices)
            .Where(hw => hw.IsActive);

        // Apply subject filter if provided
        if (request.SubjectId.HasValue)
        {
            query = query.Where(hw => hw.SubjectId == request.SubjectId.Value);
        }

        // Order by subject name, then by sequence
        var homeWorks = await query
            .OrderBy(hw => hw.Subject.Name)
            .ThenBy(hw => hw.Sequence)
            .ToListAsync(cancellationToken);

        // Map to response
        var response = homeWorks.Select(hw => new GetHomeWorkListResponse(
            hw.Id,
            hw.Name,
            hw.Sequence,
            hw.SubjectId,
            hw.Description,
            hw.IsUploadMp3,
            hw.IsUploadImage,
            hw.IsUploadVideo,
            hw.IsAnswer,
            hw.IsChoice,
            hw.Choices?.Select(c => new GetHomeWorkChoiceResponse(
                c.Id,
                c.Sequence,
                c.Name
            )).OrderBy(c => c.Sequence).ToList(),
            hw.CreatedAt,
            hw.UpdatedAt,
            hw.Subject?.Name ?? string.Empty
        )).ToList();

        return new GetHomeWorkListResult.Success(response);
    }
}

using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using homework.application.Infrastructure;
using homework.application.Entities;
using homework.application.Common;

namespace homework.application.Features.HomeWork;

public partial class HomeWorkController
{
    [HttpGet("{id}")]
    public async ValueTask<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new GetHomeWorkByIdCommand(id),
            cancellationToken);

        return result switch
        {
            GetHomeWorkByIdResult.Success success => Ok(success.HomeWork),
            GetHomeWorkByIdResult.NotFound => NotFound("Homework not found"),
            _ => StatusCode(500, "Unexpected error occurred.")
        };
    }
}

public record GetHomeWorkByIdResponse(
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
    List<GetHomeWorkByIdChoiceResponse>? Choices,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    string SubjectName
);

public record GetHomeWorkByIdChoiceResponse(
    Guid Id,
    int Sequence,
    string Name,
    bool IsCorrect
);

public record GetHomeWorkByIdResult
{
    public record Success(GetHomeWorkByIdResponse HomeWork) : GetHomeWorkByIdResult;
    public record NotFound : GetHomeWorkByIdResult;
}

public record GetHomeWorkByIdCommand(
    Guid Id
) : IRequest<GetHomeWorkByIdResult>;

internal sealed class GetHomeWorkByIdCommandHandler(ApplicationDbContext dbContext)
    : IRequestHandler<GetHomeWorkByIdCommand, GetHomeWorkByIdResult>
{
    public async Task<GetHomeWorkByIdResult> Handle(
        GetHomeWorkByIdCommand request,
        CancellationToken cancellationToken)
    {
        var homeWork = await dbContext.HomeWorks
            .Include(hw => hw.Subject)
            .Include(hw => hw.Choices)
            .FirstOrDefaultAsync(hw => hw.Id == request.Id && hw.IsActive, cancellationToken);
        
        if (homeWork == null)
        {
            return new GetHomeWorkByIdResult.NotFound();
        }

        var choiceResponses = homeWork.Choices?.Select(c => 
            new GetHomeWorkByIdChoiceResponse(c.Id, c.Sequence, c.Name, c.IsCorrect)
        ).OrderBy(c => c.Sequence).ToList();

        var response = new GetHomeWorkByIdResponse(
            homeWork.Id,
            homeWork.Name,
            homeWork.Sequence,
            homeWork.SubjectId,
            homeWork.Description,
            homeWork.IsUploadMp3,
            homeWork.IsUploadImage,
            homeWork.IsUploadVideo,
            homeWork.IsAnswer,
            homeWork.IsChoice,
            choiceResponses,
            homeWork.CreatedAt,
            homeWork.UpdatedAt,
            homeWork.Subject?.Name ?? string.Empty
        );

        return new GetHomeWorkByIdResult.Success(response);
    }
}

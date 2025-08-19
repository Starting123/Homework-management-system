using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using homework.application.Infrastructure;
using homework.application.Entities;
using homework.application.Common;

namespace homework.application.Features.HomeWork;

public partial class HomeWorkController
{
    [HttpPut("{id}")]
    public async ValueTask<IActionResult> Update(
        Guid id,
        [FromBody] UpdateHomeWorkRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new UpdateHomeWorkCommand(
                id,
                request.Name,
                request.Seq,
                request.SubjectId,
                request.Description,
                request.IsUploadMp3,
                request.IsUploadImage,
                request.IsUploadVideo,
                request.IsAnswer,
                request.IsChoice,
                request.Choices
            ),
            cancellationToken);

        return result switch
        {
            UpdateHomeWorkResult.Success success => Ok(success.HomeWork),
            UpdateHomeWorkResult.NotFound => NotFound("Homework not found"),
            UpdateHomeWorkResult.SequenceAlreadyExists => BadRequest("Sequence already exists for this subject"),
            UpdateHomeWorkResult.SubjectNotFound => NotFound("Subject not found"),
            UpdateHomeWorkResult.TooManyChoices => BadRequest("Maximum 5 choices allowed"),
            UpdateHomeWorkResult.DuplicateChoiceSequence => BadRequest("Choice sequence numbers must be unique"),
            UpdateHomeWorkResult.MultipleCorrectAnswers => BadRequest("Only one choice can be marked as correct"),
            _ => StatusCode(500, "Unexpected error occurred.")
        };
    }
}

public record UpdateHomeWorkRequest(
    string Name,
    int Seq,
    Guid SubjectId,
    string? Description,
    bool IsUploadMp3,
    bool IsUploadImage,
    bool IsUploadVideo,
    bool IsAnswer,
    bool IsChoice,
    List<UpdateChoiceRequest>? Choices
);

public record UpdateChoiceRequest(
    int Seq,
    string Name,
    bool IsCorrect = false
);

public record UpdateHomeWorkResponse(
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
    List<UpdateChoiceResponse>? Choices,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record UpdateChoiceResponse(
    Guid Id,
    int Sequence,
    string Name,
    bool IsCorrect
);

public record UpdateHomeWorkResult
{
    public record Success(UpdateHomeWorkResponse HomeWork) : UpdateHomeWorkResult;
    public record NotFound : UpdateHomeWorkResult;
    public record SequenceAlreadyExists : UpdateHomeWorkResult;
    public record SubjectNotFound : UpdateHomeWorkResult;
    public record TooManyChoices : UpdateHomeWorkResult;
    public record DuplicateChoiceSequence : UpdateHomeWorkResult;
    public record MultipleCorrectAnswers : UpdateHomeWorkResult;
}

public record UpdateHomeWorkCommand(
    Guid Id,
    string Name,
    int Seq,
    Guid SubjectId,
    string? Description,
    bool IsUploadMp3,
    bool IsUploadImage,
    bool IsUploadVideo,
    bool IsAnswer,
    bool IsChoice,
    List<UpdateChoiceRequest>? Choices
) : IRequest<UpdateHomeWorkResult>;

internal sealed class UpdateHomeWorkCommandHandler(ApplicationDbContext dbContext)
    : IRequestHandler<UpdateHomeWorkCommand, UpdateHomeWorkResult>
{
    public async Task<UpdateHomeWorkResult> Handle(
        UpdateHomeWorkCommand request,
        CancellationToken cancellationToken)
    {
        // Check if homework exists
        var homeWork = await dbContext.HomeWorks
            .Include(hw => hw.Choices)
            .FirstOrDefaultAsync(hw => hw.Id == request.Id && hw.IsActive, cancellationToken);
        
        if (homeWork == null)
        {
            return new UpdateHomeWorkResult.NotFound();
        }

        // Check if subject exists
        var subjectExists = await dbContext.Subjects
            .AnyAsync(s => s.Id == request.SubjectId && s.IsActive, cancellationToken);
        
        if (!subjectExists)
        {
            return new UpdateHomeWorkResult.SubjectNotFound();
        }

        // Check if sequence already exists for this subject (excluding current homework)
        var sequenceExists = await dbContext.HomeWorks
            .AnyAsync(hw => hw.SubjectId == request.SubjectId && 
                           hw.Sequence == request.Seq && 
                           hw.Id != request.Id && 
                           hw.IsActive, cancellationToken);
        
        if (sequenceExists)
        {
            return new UpdateHomeWorkResult.SequenceAlreadyExists();
        }

        // Validate choices if IsChoice is true
        if (request.IsChoice)
        {
            if (request.Choices == null || !request.Choices.Any())
            {
                return new UpdateHomeWorkResult.TooManyChoices();
            }

            if (request.Choices.Count > 5)
            {
                return new UpdateHomeWorkResult.TooManyChoices();
            }

            var choiceSequences = request.Choices.Select(c => c.Seq).ToList();
            if (choiceSequences.Count != choiceSequences.Distinct().Count())
            {
                return new UpdateHomeWorkResult.DuplicateChoiceSequence();
            }

            var correctChoices = request.Choices.Count(c => c.IsCorrect);
            if (correctChoices > 1)
            {
                return new UpdateHomeWorkResult.MultipleCorrectAnswers();
            }
        }

        // Update homework properties
        homeWork.Update(
            request.Name,
            request.Description,
            request.SubjectId,
            request.Seq,
            request.IsUploadMp3,
            request.IsUploadImage,
            request.IsUploadVideo,
            request.IsAnswer,
            request.IsChoice
        );

        // Handle choices
        if (request.IsChoice && request.Choices != null)
        {
            // Remove existing choices
            if (homeWork.Choices != null)
            {
                dbContext.RemoveRange(homeWork.Choices);
            }

            // Add new choices
            homeWork.Choices = request.Choices.Select(choice => 
                Choice.Create(choice.Name, choice.Seq, homeWork.Id, choice.IsCorrect)
            ).ToList();
        }
        else
        {
            // Remove all choices if IsChoice is false
            if (homeWork.Choices != null)
            {
                dbContext.RemoveRange(homeWork.Choices);
                homeWork.Choices = null;
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        // Create response
        var choiceResponses = homeWork.Choices?.Select(c => 
            new UpdateChoiceResponse(c.Id, c.Sequence, c.Name, c.IsCorrect)
        ).ToList();

        var response = new UpdateHomeWorkResponse(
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
            homeWork.UpdatedAt
        );

        return new UpdateHomeWorkResult.Success(response);
    }
}

using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using homework.application.Infrastructure;
using homework.application.Entities;

namespace homework.application.Features.Admin;

public partial class AdminController
{
    [HttpPost("homework")]
    public async ValueTask<IActionResult> CreateHomeWork(
        [FromBody] CreateHomeWorkRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new CreateHomeWorkCommand(
                request.AdminUserId,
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
            CreateHomeWorkResult.Success success => Ok(success.Message),
            CreateHomeWorkResult.AdminNotFound => BadRequest("Admin user not found"),
            CreateHomeWorkResult.Unauthorized => BadRequest("Unauthorized: User does not have admin privileges"),
            CreateHomeWorkResult.SequenceAlreadyExists => BadRequest("Sequence already exists for this subject"),
            CreateHomeWorkResult.SubjectNotFound => BadRequest("Subject not found"),
            CreateHomeWorkResult.TooManyChoices => BadRequest("Maximum 5 choices allowed"),
            CreateHomeWorkResult.DuplicateChoiceSequence => BadRequest("Choice sequence numbers must be unique"),
            CreateHomeWorkResult.MultipleCorrectAnswers => BadRequest("Only one choice can be marked as correct"),
            _ => StatusCode(500, "Unexpected error occurred.")
        };
    }
}

public record CreateHomeWorkRequest(
    Guid AdminUserId,
    string Name,
    int Seq,
    Guid SubjectId,
    string? Description,
    bool IsUploadMp3,
    bool IsUploadImage,
    bool IsUploadVideo,
    bool IsAnswer,
    bool IsChoice,
    List<CreateChoiceRequest>? Choices
);

public record CreateChoiceRequest(
    int Seq,
    string Name,
    bool IsCorrect = false
);

public record CreateHomeWorkResult
{
    public record Success(string Message) : CreateHomeWorkResult;
    public record AdminNotFound : CreateHomeWorkResult;
    public record Unauthorized : CreateHomeWorkResult;
    public record SequenceAlreadyExists : CreateHomeWorkResult;
    public record SubjectNotFound : CreateHomeWorkResult;
    public record TooManyChoices : CreateHomeWorkResult;
    public record DuplicateChoiceSequence : CreateHomeWorkResult;
    public record MultipleCorrectAnswers : CreateHomeWorkResult;
}

public record CreateHomeWorkCommand(
    Guid AdminUserId,
    string Name,
    int Seq,
    Guid SubjectId,
    string? Description,
    bool IsUploadMp3,
    bool IsUploadImage,
    bool IsUploadVideo,
    bool IsAnswer,
    bool IsChoice,
    List<CreateChoiceRequest>? Choices
) : IRequest<CreateHomeWorkResult>;

internal sealed class CreateHomeWorkCommandHandler(ApplicationDbContext dbContext)
    : IRequestHandler<CreateHomeWorkCommand, CreateHomeWorkResult>
{
    public async Task<CreateHomeWorkResult> Handle(
        CreateHomeWorkCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Check if admin user exists and has admin role
            var adminUser = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == request.AdminUserId, cancellationToken);

            if (adminUser == null)
            {
                return new CreateHomeWorkResult.AdminNotFound();
            }

            if (adminUser.Role != "Admin")
            {
                return new CreateHomeWorkResult.Unauthorized();
            }

            var subjectExists = await dbContext.Subjects
                .AnyAsync(s => s.Id == request.SubjectId && s.IsActive, cancellationToken);

            if (!subjectExists)
            {
                return new CreateHomeWorkResult.SubjectNotFound();
            }

            var sequenceExists = await dbContext.HomeWorks
                .AnyAsync(hw => hw.SubjectId == request.SubjectId && hw.Sequence == request.Seq, cancellationToken);

            if (sequenceExists)
            {
                return new CreateHomeWorkResult.SequenceAlreadyExists();
            }

            if (request.IsChoice)
            {
                if (request.Choices == null || !request.Choices.Any())
                {
                    return new CreateHomeWorkResult.TooManyChoices();
                }

                if (request.Choices.Count > 5)
                {
                    return new CreateHomeWorkResult.TooManyChoices();
                }

                var choiceSequences = request.Choices.Select(c => c.Seq).ToList();
                if (choiceSequences.Count != choiceSequences.Distinct().Count())
                {
                    return new CreateHomeWorkResult.DuplicateChoiceSequence();
                }

                var correctChoices = request.Choices.Count(c => c.IsCorrect);
                if (correctChoices > 1)
                {
                    return new CreateHomeWorkResult.MultipleCorrectAnswers();
                }
            }

            var homeWork = new HomeWork(
                Guid.NewGuid(),
                request.Name,
                request.Description,
                request.Seq,
                request.SubjectId,
                request.IsUploadMp3,
                request.IsUploadImage,
                request.IsUploadVideo,
                request.IsAnswer,
                request.IsChoice
            );

            if (request.IsChoice && request.Choices != null)
            {
                homeWork.Choices = request.Choices.Select(choice =>
                    Choice.Create(choice.Name, choice.Seq, homeWork.Id, choice.IsCorrect)
                ).ToList();
            }

            dbContext.HomeWorks.Add(homeWork);
            await dbContext.SaveChangesAsync(cancellationToken);

            return new CreateHomeWorkResult.Success("Homework created successfully");
        }
        catch (Exception)
        {
            return new CreateHomeWorkResult.Unauthorized();
        }
    }
}

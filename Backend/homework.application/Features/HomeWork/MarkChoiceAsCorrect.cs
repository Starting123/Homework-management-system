using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using homework.application.Infrastructure;
using homework.application.Entities;
using homework.application.Common;

namespace homework.application.Features.HomeWork;

public partial class HomeWorkController
{
    [HttpPut("{homeWorkId}/choices/{choiceId}/mark-correct")]
    public async ValueTask<IActionResult> MarkChoiceAsCorrect(
        Guid homeWorkId,
        Guid choiceId,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new MarkChoiceAsCorrectCommand(homeWorkId, choiceId),
            cancellationToken);

        return result switch
        {
            MarkChoiceAsCorrectResult.Success success => Ok(success.Response),
            MarkChoiceAsCorrectResult.HomeWorkNotFound => NotFound("Homework not found"),
            MarkChoiceAsCorrectResult.ChoiceNotFound => NotFound("Choice not found"),
            MarkChoiceAsCorrectResult.ChoiceNotBelongToHomeWork => BadRequest("Choice does not belong to this homework"),
            _ => StatusCode(500, "Unexpected error occurred.")
        };
    }

    [HttpPut("{homeWorkId}/choices/{choiceId}/mark-incorrect")]
    public async ValueTask<IActionResult> MarkChoiceAsIncorrect(
        Guid homeWorkId,
        Guid choiceId,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new MarkChoiceAsIncorrectCommand(homeWorkId, choiceId),
            cancellationToken);

        return result switch
        {
            MarkChoiceAsIncorrectResult.Success success => Ok(success.Response),
            MarkChoiceAsIncorrectResult.HomeWorkNotFound => NotFound("Homework not found"),
            MarkChoiceAsIncorrectResult.ChoiceNotFound => NotFound("Choice not found"),
            MarkChoiceAsIncorrectResult.ChoiceNotBelongToHomeWork => BadRequest("Choice does not belong to this homework"),
            _ => StatusCode(500, "Unexpected error occurred.")
        };
    }
}

public record MarkChoiceAsCorrectCommand(Guid HomeWorkId, Guid ChoiceId) : IRequest<MarkChoiceAsCorrectResult>;
public record MarkChoiceAsIncorrectCommand(Guid HomeWorkId, Guid ChoiceId) : IRequest<MarkChoiceAsIncorrectResult>;

public abstract record MarkChoiceAsCorrectResult
{
    public sealed record Success(MarkChoiceResponse Response) : MarkChoiceAsCorrectResult;
    public sealed record HomeWorkNotFound : MarkChoiceAsCorrectResult;
    public sealed record ChoiceNotFound : MarkChoiceAsCorrectResult;
    public sealed record ChoiceNotBelongToHomeWork : MarkChoiceAsCorrectResult;
}

public abstract record MarkChoiceAsIncorrectResult
{
    public sealed record Success(MarkChoiceResponse Response) : MarkChoiceAsIncorrectResult;
    public sealed record HomeWorkNotFound : MarkChoiceAsIncorrectResult;
    public sealed record ChoiceNotFound : MarkChoiceAsIncorrectResult;
    public sealed record ChoiceNotBelongToHomeWork : MarkChoiceAsIncorrectResult;
}

public record MarkChoiceResponse(
    Guid Id,
    int Sequence,
    string Name,
    bool IsCorrect,
    DateTime UpdatedAt
);

internal sealed class MarkChoiceAsCorrectCommandHandler(ApplicationDbContext dbContext)
    : IRequestHandler<MarkChoiceAsCorrectCommand, MarkChoiceAsCorrectResult>
{
    public async Task<MarkChoiceAsCorrectResult> Handle(
        MarkChoiceAsCorrectCommand request,
        CancellationToken cancellationToken)
    {
        // Check if homework exists
        var homeWork = await dbContext.HomeWorks
            .Include(hw => hw.Choices)
            .FirstOrDefaultAsync(hw => hw.Id == request.HomeWorkId && hw.IsActive, cancellationToken);
        
        if (homeWork == null)
        {
            return new MarkChoiceAsCorrectResult.HomeWorkNotFound();
        }

        // Find the choice
        var choice = homeWork.Choices?.FirstOrDefault(c => c.Id == request.ChoiceId && c.IsActive);
        if (choice == null)
        {
            return new MarkChoiceAsCorrectResult.ChoiceNotFound();
        }

        // Mark all other choices as incorrect first
        if (homeWork.Choices != null)
        {
            foreach (var otherChoice in homeWork.Choices.Where(c => c.Id != request.ChoiceId && c.IsActive))
            {
                otherChoice.MarkAsIncorrect();
            }
        }

        // Mark the selected choice as correct
        choice.MarkAsCorrect();

        await dbContext.SaveChangesAsync(cancellationToken);

        var response = new MarkChoiceResponse(
            choice.Id,
            choice.Sequence,
            choice.Name,
            choice.IsCorrect,
            choice.UpdatedAt ?? choice.CreatedAt
        );

        return new MarkChoiceAsCorrectResult.Success(response);
    }
}

internal sealed class MarkChoiceAsIncorrectCommandHandler(ApplicationDbContext dbContext)
    : IRequestHandler<MarkChoiceAsIncorrectCommand, MarkChoiceAsIncorrectResult>
{
    public async Task<MarkChoiceAsIncorrectResult> Handle(
        MarkChoiceAsIncorrectCommand request,
        CancellationToken cancellationToken)
    {
        // Check if homework exists
        var homeWork = await dbContext.HomeWorks
            .Include(hw => hw.Choices)
            .FirstOrDefaultAsync(hw => hw.Id == request.HomeWorkId && hw.IsActive, cancellationToken);
        
        if (homeWork == null)
        {
            return new MarkChoiceAsIncorrectResult.HomeWorkNotFound();
        }

        // Find the choice
        var choice = homeWork.Choices?.FirstOrDefault(c => c.Id == request.ChoiceId && c.IsActive);
        if (choice == null)
        {
            return new MarkChoiceAsIncorrectResult.ChoiceNotFound();
        }

        // Mark the choice as incorrect
        choice.MarkAsIncorrect();

        await dbContext.SaveChangesAsync(cancellationToken);

        var response = new MarkChoiceResponse(
            choice.Id,
            choice.Sequence,
            choice.Name,
            choice.IsCorrect,
            choice.UpdatedAt ?? choice.CreatedAt
        );

        return new MarkChoiceAsIncorrectResult.Success(response);
    }
}

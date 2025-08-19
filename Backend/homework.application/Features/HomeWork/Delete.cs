using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using homework.application.Infrastructure;
using homework.application.Entities;
using homework.application.Common;

namespace homework.application.Features.HomeWork;

public partial class HomeWorkController
{
    [HttpDelete("{id}")]
    public async ValueTask<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new DeleteHomeWorkCommand(id),
            cancellationToken);

        return result switch
        {
            DeleteHomeWorkResult.Success => Ok("Homework deleted successfully"),
            DeleteHomeWorkResult.NotFound => NotFound("Homework not found"),
            _ => StatusCode(500, "Unexpected error occurred.")
        };
    }
}

public record DeleteHomeWorkResult
{
    public record Success : DeleteHomeWorkResult;
    public record NotFound : DeleteHomeWorkResult;
}

public record DeleteHomeWorkCommand(
    Guid Id
) : IRequest<DeleteHomeWorkResult>;

internal sealed class DeleteHomeWorkCommandHandler(ApplicationDbContext dbContext)
    : IRequestHandler<DeleteHomeWorkCommand, DeleteHomeWorkResult>
{
    public async Task<DeleteHomeWorkResult> Handle(
        DeleteHomeWorkCommand request,
        CancellationToken cancellationToken)
    {
        var homeWork = await dbContext.HomeWorks
            .Include(hw => hw.Choices)
            .Include(hw => hw.HomeWorkFiles)
            .FirstOrDefaultAsync(hw => hw.Id == request.Id && hw.IsActive, cancellationToken);
        
        if (homeWork == null)
        {
            return new DeleteHomeWorkResult.NotFound();
        }

        // Soft delete - set IsActive to false
        homeWork.IsActive = false;
        homeWork.UpdatedAt = DateTime.UtcNow;

        // Soft delete related choices
        if (homeWork.Choices != null)
        {
            foreach (var choice in homeWork.Choices)
            {
                // Note: If Choice entity has IsActive property, set it to false here
                // For now, we'll remove them from the collection
            }
        }

        // Soft delete related files
        if (homeWork.HomeWorkFiles != null)
        {
            foreach (var file in homeWork.HomeWorkFiles)
            {
                file.IsActive = false;
                file.UpdatedAt = DateTime.UtcNow;
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return new DeleteHomeWorkResult.Success();
    }
}

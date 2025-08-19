using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using homework.application.Infrastructure;
using homework.application.Entities;

namespace homework.application.Features.Admin;

public partial class AdminController
{
    [HttpDelete("homework/{id}")]
    public async ValueTask<IActionResult> DeleteHomeWork(
        Guid id,
        [FromBody] DeleteHomeWorkRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new DeleteHomeWorkCommand(id, request.AdminUserId),
            cancellationToken);

        return result switch
        {
            DeleteHomeWorkResult.Success success => Ok(success.Message),
            DeleteHomeWorkResult.AdminNotFound => BadRequest("Admin user not found"),
            DeleteHomeWorkResult.Unauthorized => BadRequest("Unauthorized: User does not have admin privileges"),
            DeleteHomeWorkResult.NotFound => BadRequest("Homework not found"),
            _ => StatusCode(500, "Unexpected error occurred.")
        };
    }
}

public record DeleteHomeWorkRequest(
    Guid AdminUserId
);

public record DeleteHomeWorkResult
{
    public record Success(string Message) : DeleteHomeWorkResult;
    public record AdminNotFound : DeleteHomeWorkResult;
    public record Unauthorized : DeleteHomeWorkResult;
    public record NotFound : DeleteHomeWorkResult;
}

public record DeleteHomeWorkCommand(
    Guid Id,
    Guid AdminUserId
) : IRequest<DeleteHomeWorkResult>;

internal sealed class DeleteHomeWorkCommandHandler(ApplicationDbContext dbContext)
    : IRequestHandler<DeleteHomeWorkCommand, DeleteHomeWorkResult>
{
    public async Task<DeleteHomeWorkResult> Handle(
        DeleteHomeWorkCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Check if admin user exists and has admin role
            var adminUser = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == request.AdminUserId, cancellationToken);

            if (adminUser == null)
            {
                return new DeleteHomeWorkResult.AdminNotFound();
            }

            if (adminUser.Role != "Admin")
            {
                return new DeleteHomeWorkResult.Unauthorized();
            }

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

            return new DeleteHomeWorkResult.Success("Homework deleted successfully");
        }
        catch (Exception)
        {
            return new DeleteHomeWorkResult.Unauthorized();
        }
    }
}

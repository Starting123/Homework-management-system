using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using homework.application.Infrastructure;
using homework.application.Entities;

namespace homework.application.Features.Admin;

public partial class AdminController
{
    [HttpPut("{userId}")]
    public async ValueTask<IActionResult> UpdateRole(
        [FromRoute] Guid userId,
        [FromBody] UpdateRoleRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new UpdateRoleQuery(userId, request.AdminUserId, request.Role),
            cancellationToken);

        return result switch
        {
            UpdateRoleResult.Success success => Ok(success.Message),
            UpdateRoleResult.AdminNotFound => BadRequest("Admin user not found"),
            UpdateRoleResult.Unauthorized => BadRequest("Unauthorized: User does not have admin privileges"),
            UpdateRoleResult.UserNotFound => BadRequest("User to update not found"),
            _ => StatusCode(500, "Unexpected error occurred.")
        };
    }
}

public record UpdateRoleRequest(
    Guid AdminUserId,
    string Role
);

public record UpdateRoleResult
{
    public record Success(string Message) : UpdateRoleResult;
    public record AdminNotFound : UpdateRoleResult;
    public record Unauthorized : UpdateRoleResult;
    public record UserNotFound : UpdateRoleResult;
}

public record UpdateRoleQuery(
    Guid UserId,
    Guid AdminUserId,
    string Role
) : IRequest<UpdateRoleResult>;

internal sealed class UpdateRoleQueryHandler(ApplicationDbContext dbContext)
    : IRequestHandler<UpdateRoleQuery, UpdateRoleResult>
{
    public async Task<UpdateRoleResult> Handle(
        UpdateRoleQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var adminUser = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == request.AdminUserId, cancellationToken);

            if (adminUser == null)
            {
                return new UpdateRoleResult.AdminNotFound();
            }

            if (adminUser.Role != "Admin")
            {
                return new UpdateRoleResult.Unauthorized();
            }

            var userToUpdate = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

            if (userToUpdate == null)
            {
                return new UpdateRoleResult.UserNotFound();
            }

            userToUpdate.Role = request.Role;
            userToUpdate.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync(cancellationToken);

            return new UpdateRoleResult.Success("Role updated successfully");
        }
        catch (Exception)
        {
            return new UpdateRoleResult.Unauthorized();
        }
    }
}

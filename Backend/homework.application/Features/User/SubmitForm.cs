using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using homework.application.Infrastructure;
using homework.application.Entities;

namespace homework.application.Features.User;

public partial class UserController
{
    [HttpPost("submit-form")]
    public async ValueTask<IActionResult> SubmitForm(
        [FromBody] SubmitFormRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new SubmitFormCommand(
                request.LineUserId,
                request.FirstName,
                request.LastName,
                request.Nickname,
                request.LineId
            ),
            cancellationToken);

        return result switch
        {
            SubmitFormResult.Success success => Ok(success.User),
            _ => StatusCode(500, "Unexpected error occurred.")
        };
    }
}

public record SubmitFormRequest(
    string LineUserId,
    string FirstName,
    string LastName,
    string Nickname,
    string LineId
);

public record SubmitFormResponse(
    Guid UserId,
    string FirstName,
    string LastName,
    string Nickname,
    string LineUserId,
    string LineId,
    string? LinePictureUrl,
    string Role
);

public record SubmitFormResult
{
    public record Success(SubmitFormResponse User) : SubmitFormResult;
}

public record SubmitFormCommand(
    string LineUserId,
    string FirstName,
    string LastName,
    string Nickname,
    string LineId
) : IRequest<SubmitFormResult>;

internal sealed class SubmitFormCommandHandler(ApplicationDbContext dbContext)
    : IRequestHandler<SubmitFormCommand, SubmitFormResult>
{
    public async Task<SubmitFormResult> Handle(
        SubmitFormCommand request,
        CancellationToken cancellationToken)
    {
        var existingUser = await dbContext.Users
            .FirstOrDefaultAsync(u => u.LineUserId == request.LineUserId, cancellationToken);

        if (existingUser != null)
        {
            existingUser.FirstName = request.FirstName;
            existingUser.LastName = request.LastName;
            existingUser.Nickname = request.Nickname;
            existingUser.LineId = request.LineId;
            existingUser.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync(cancellationToken);

            var response = new SubmitFormResponse(
                existingUser.Id,
                existingUser.FirstName ?? "",
                existingUser.LastName ?? "",
                existingUser.Nickname ?? "",
                existingUser.LineUserId,
                existingUser.LineId ?? "",
                existingUser.LinePictureUrl,
                existingUser.Role ?? "Student"
            );

            return new SubmitFormResult.Success(response);
        }
        else
        {
            var newUser = new homework.application.Entities.User(
                Guid.NewGuid(),
                request.LineUserId,
                "", // LineDisplayName - will be updated
                "", // LinePictureUrl - will be updated
                request.LineId,
                request.FirstName,
                request.LastName,
                "Student" // Default role
            )
            {
                Nickname = request.Nickname
            };

            dbContext.Users.Add(newUser);
            await dbContext.SaveChangesAsync(cancellationToken);

            var response = new SubmitFormResponse(
                newUser.Id,
                newUser.FirstName ?? "",
                newUser.LastName ?? "",
                newUser.Nickname ?? "",
                newUser.LineUserId,
                newUser.LineId ?? "",
                newUser.LinePictureUrl,
                newUser.Role ?? "Student"
            );

            return new SubmitFormResult.Success(response);
        }
    }
}

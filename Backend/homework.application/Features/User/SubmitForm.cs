using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using homework.application.Infrastructure;
using homework.application.Entities;
using homework.application.Common.Extensions;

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
                request.LineId,
                request.Code
            ),
            cancellationToken);

        return result switch
        {
            SubmitFormResult.Success success => Ok(success.User),
            SubmitFormResult.CodeAlreadyExists message => BadRequest(message.Message),
            SubmitFormResult.BuddyCreated => Ok(new { message = "Buddy created successfully", user = result }),
            _ => StatusCode(500, "Unexpected error occurred.")
        };
    }
}

public record SubmitFormRequest(
    string LineUserId,
    string FirstName,
    string LastName,
    string Nickname,
    string LineId,
    string? Code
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
    public record CodeAlreadyExists(string Message) : SubmitFormResult;
    public record BuddyCreated(SubmitFormResponse User, BuddyResponse Buddy) : SubmitFormResult;
}

public record BuddyResponse(
    Guid Id,
    Guid UserId1,
    Guid UserId2,
    string CodeRef
);

public record SubmitFormCommand(
    string LineUserId,
    string FirstName,
    string LastName,
    string Nickname,
    string LineId,
    string? Code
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
            if (!string.IsNullOrEmpty(request.Code))
            {
                var existingBuddy = await dbContext.Buddies
                    .FirstOrDefaultAsync(b => b.CodeRef == request.Code, cancellationToken);

                if (existingBuddy != null)
                {
                    return new SubmitFormResult.CodeAlreadyExists("ไม่สามารถ ใช้รหัสนี้ได้");
                }
            }

            var existingCodes = await dbContext.Buddies
                .Select(b => b.CodeRef)
                .ToListAsync(cancellationToken);

            var userCode = CodeGenerator.GenerateUniqueCode(existingCodes);

            var newUser = new homework.application.Entities.User(
                Guid.NewGuid(),
                request.LineUserId,
                "",
                "",
                request.LineId,
                request.FirstName,
                request.LastName,
                "Student",
                userCode
            )
            {
                Nickname = request.Nickname
            };

            dbContext.Users.Add(newUser);
            await dbContext.SaveChangesAsync(cancellationToken);

            Buddy? buddy = null;
            if (!string.IsNullOrEmpty(request.Code))
            {
                var buddyUser = await dbContext.Users
                    .FirstOrDefaultAsync(u => u.Code == request.Code, cancellationToken);

                if (buddyUser != null)
                {
                    buddy = Buddy.Create(newUser.Id, buddyUser.Id, request.Code);
                    dbContext.Buddies.Add(buddy);
                    await dbContext.SaveChangesAsync(cancellationToken);
                }
            }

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

            if (buddy != null)
            {
                var buddyResponse = new BuddyResponse(
                    buddy.Id,
                    buddy.UserId1,
                    buddy.UserId2,
                    buddy.CodeRef
                );
                return new SubmitFormResult.BuddyCreated(response, buddyResponse);
            }

            return new SubmitFormResult.Success(response);
        }
    }
}

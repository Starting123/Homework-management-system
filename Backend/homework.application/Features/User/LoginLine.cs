using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using homework.application.Infrastructure;
using homework.application.Entities;

namespace homework.application.Features.User;

public partial class UserController
{
    [HttpPost("login-line")]
    public async ValueTask<IActionResult> LoginLine(
        [FromBody] LoginLineRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new LoginLineQuery(request.LineUserId),
            cancellationToken);

        return result switch
        {
            LoginLineResult.Success success => Ok(success.User),
            LoginLineResult.NotFound => NotFound("User not found"),
            _ => StatusCode(500, "Unexpected error occurred.")
        };
    }
}

public record LoginLineRequest(string LineUserId);

public record LoginLineResponse(
    Guid UserId,
    string? FirstName,
    string? LastName,
    string? Nickname,
    string LineUserId,
    string? LineId,
    string? LinePictureUrl,
    string? Role
);

public record LoginLineResult
{
    public record Success(LoginLineResponse User) : LoginLineResult;
    public record NotFound : LoginLineResult;
}

public record LoginLineQuery(string LineUserId) : IRequest<LoginLineResult>;

internal sealed class LoginLineQueryHandler(ApplicationDbContext dbContext)
    : IRequestHandler<LoginLineQuery, LoginLineResult>
{
    public async Task<LoginLineResult> Handle(
        LoginLineQuery request,
        CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.LineUserId == request.LineUserId, cancellationToken);

        if (user == null)
        {
            return new LoginLineResult.NotFound();
        }

        var response = new LoginLineResponse(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Nickname,
            user.LineUserId,
            user.LineId,
            user.LinePictureUrl,
            user.Role
        );

        return new LoginLineResult.Success(response);
    }
}

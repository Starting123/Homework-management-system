using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using homework.application.Infrastructure;
using homework.application.Entities;

namespace homework.application.Features.User;

public partial class UserController
{
    [HttpGet("info/{lineUserId}")]
    public async ValueTask<IActionResult> GetUserInfo(
        string lineUserId,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new GetUserInfoQuery(lineUserId),
            cancellationToken);

        return result switch
        {
            GetUserInfoResult.Success success => Ok(success.User),
            GetUserInfoResult.NotFound => NotFound("User not found"),
            _ => StatusCode(500, "Unexpected error occurred.")
        };
    }
}

public record GetUserInfoResponse(
    Guid UserId,
    string FirstName,
    string LastName,
    string Nickname,
    string LineUserId,
    string LineId,
    string? LinePictureUrl,
    string Role
);

public record GetUserInfoResult
{
    public record Success(GetUserInfoResponse User) : GetUserInfoResult;
    public record NotFound : GetUserInfoResult;
}

public record GetUserInfoQuery(string LineUserId) : IRequest<GetUserInfoResult>;

internal sealed class GetUserInfoQueryHandler(ApplicationDbContext dbContext)
    : IRequestHandler<GetUserInfoQuery, GetUserInfoResult>
{
    public async Task<GetUserInfoResult> Handle(
        GetUserInfoQuery request,
        CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.LineUserId == request.LineUserId, cancellationToken);

        if (user == null)
        {
            return new GetUserInfoResult.NotFound();
        }

        var response = new GetUserInfoResponse(
            user.Id,
            user.FirstName ?? "",
            user.LastName ?? "",
            user.Nickname ?? "",
            user.LineUserId,
            user.LineId ?? "",
            user.LinePictureUrl,
            user.Role ?? "Student"
        );

        return new GetUserInfoResult.Success(response);
    }
}

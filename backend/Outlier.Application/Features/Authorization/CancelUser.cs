using MediatR;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;
using Microsoft.AspNetCore.Authorization;
using Outlier.Application.Common.Constants;

namespace Outlier.Application.Features.Authorization.Customer;

public partial class AuthorizationController
{
    [Authorize(AuthenticationSchemes = AuthenticationSchemes.User)]
    [HttpPost("cancel")]
    public async ValueTask<IActionResult> CancelUserAsync(
       CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new CancelUserCommand(Entities.UserId.From(Guid.Parse(this.UserId!.Value))),
            cancellationToken);

        return result switch
        {
            CancelUserResult.Success => this.Ok(),
            CancelUserResult.Unauthorized => this.Unauthorized(),
            _ => throw new NotSupportedException(),
        };
    }
}

public record CancelUserResult
{
    public sealed record Success() : CancelUserResult;

    public sealed record Unauthorized() : CancelUserResult;
}

public sealed record CancelUserCommand(UserId UserId)
    : IRequest<CancelUserResult>;

internal class CancelUserHandle(OutlierDbContext dbContext)
    : IRequestHandler<CancelUserCommand, CancelUserResult>
{
    public async Task<CancelUserResult> Handle(
        CancelUserCommand command,
        CancellationToken cancellationToken)
    {
        var user =
            await dbContext.User
                           .SingleOrDefaultAsync(u =>
                                u.Id == command.UserId, cancellationToken);

        if (user is null || !user.Active || !user.Registered || user.Cancelled)
        {
            return new CancelUserResult.Unauthorized();
        }

        user.Cancel();

        dbContext.User.Update(user);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new CancelUserResult.Success();
    }
}
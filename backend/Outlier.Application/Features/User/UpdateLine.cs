using MediatR;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;

namespace Outlier.Application.Features.User;

public partial class UserController
{
    [HttpPut("line")]
    public async ValueTask<IActionResult> UpdateLineAsync(
       [FromForm] UpdateLineRequest request,
       CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new UpdateLineCommand(
                Entities.UserId.From(Guid.Parse(this.UserId!.Value)),
                request.LineDisplayName,
                request.LinePictureUrl),
            cancellationToken);

        return result switch
        {
            UpdateLineResult.Success => this.Ok(),
            UpdateLineResult.NotFound => this.NotFound(),
            _ => throw new NotSupportedException(),
        };
    }
}

public sealed record UpdateLineRequest(
    string? LineDisplayName,
    string? LinePictureUrl);

public record UpdateLineResult
{
    public sealed record Success() : UpdateLineResult;

    public sealed record NotFound() : UpdateLineResult;
}

public sealed record UpdateLineCommand(
    UserId UserId,
    string? LineDisplayName,
    string? LinePictureUrl)
    : IRequest<UpdateLineResult>;

internal class UpdateLineHandle(
    OutlierDbContext dbContext)
    : IRequestHandler<UpdateLineCommand, UpdateLineResult>
{
    public async Task<UpdateLineResult> Handle(
        UpdateLineCommand command,
        CancellationToken cancellationToken)
    {
        var user =
            await dbContext.User
                           .SingleOrDefaultAsync(c =>
                                c.Id == command.UserId, cancellationToken);

        if (user is null)
        {
            return new UpdateLineResult.NotFound();
        }

        user.UpdateLine(command.LineDisplayName, command.LinePictureUrl);

        dbContext.User.Update(user);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new UpdateLineResult.Success();
    }
}
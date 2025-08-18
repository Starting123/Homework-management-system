using MediatR;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Infrastructure;
using Outlier.Application.Entities;

namespace Outlier.Application.Features.Log;

public partial class LogController
{
    [HttpPost("state")]
    public async ValueTask<IActionResult> SaveStateAsync(
       [FromForm] SaveStateRequest request,
       CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new SaveStateCommand(
                Entities.UserId.From(Guid.Parse(this.UserId!.Value)),
                request.State,
                request.Os),
            cancellationToken);

        return result switch
        {
            SaveStateResult.Success => this.Ok(),
            _ => throw new NotSupportedException(),
        };
    }
}

public sealed record SaveStateRequest(
    UserId UserId,
    string State,
    string? Os);

public record SaveStateResult
{
    public sealed record Success() : SaveStateResult;
}

public sealed record SaveStateCommand(
    UserId UserId,
    string State,
    string? Os)
    : IRequest<SaveStateResult>;

internal class SaveStateHandle(
    OutlierDbContext dbContext)
    : IRequestHandler<SaveStateCommand, SaveStateResult>
{
    public async Task<SaveStateResult> Handle(
        SaveStateCommand command,
        CancellationToken cancellationToken)
    {
        var state =
            new State(
                command.UserId,
                command.State,
                command.Os);

        dbContext.State.Add(state);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new SaveStateResult.Success();
    }
}
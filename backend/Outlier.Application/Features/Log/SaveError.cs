using MediatR;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Infrastructure;
using Outlier.Application.Entities;
using Microsoft.AspNetCore.Authorization;

namespace Outlier.Application.Features.Log;

public partial class LogController
{
    [AllowAnonymous]
    [HttpPost("error")]
    public async ValueTask<IActionResult> SaveErrorAsync(
       [FromForm] SaveErrorRequest request,
       CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new SaveErrorCommand(
                request.UserId.HasValue ? Entities.UserId.From(request.UserId ?? Guid.Empty) : null,
                request.Message,
                request.Stack,
                request.Detail),
            cancellationToken);

        return result switch
        {
            SaveErrorResult.Success => this.Ok(),
            _ => throw new NotSupportedException(),
        };
    }
}

public sealed record SaveErrorRequest(
    Guid? UserId,
    string? Message,
    string? Stack,
    string? Detail);

public record SaveErrorResult
{
    public sealed record Success() : SaveErrorResult;
}

public sealed record SaveErrorCommand(
    UserId? UserId,
    string? Message,
    string? Stack,
    string? Detail)
    : IRequest<SaveErrorResult>;

internal class SaveErrorHandle(
    OutlierDbContext dbContext)
    : IRequestHandler<SaveErrorCommand, SaveErrorResult>
{
    public async Task<SaveErrorResult> Handle(
        SaveErrorCommand command,
        CancellationToken cancellationToken)
    {
        var error =
                new Error(
                    command.Message ?? string.Empty,
                    command.Stack,
                    command.Detail,
                    ErrorSite.Client,
                    command.UserId);

        dbContext.Error.Add(error);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new SaveErrorResult.Success();
    }
}
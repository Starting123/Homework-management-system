using MediatR;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Infrastructure;
using Outlier.Application.Entities;
using Microsoft.AspNetCore.Authorization;
using FluentValidation;

namespace Outlier.Application.Features.Log;

public partial class LogController
{
    [AllowAnonymous]
    [HttpPost("pageview")]
    public async ValueTask<IActionResult> SavePageViewAsync(
       [FromForm] SavePageViewRequest request,
       CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new SavePageViewCommand(
                request.UserId.HasValue ? Entities.UserId.From(request.UserId ?? Guid.Empty) : null,
                request.Path),
            cancellationToken);

        return result switch
        {
            SavePageViewResult.Success => this.Ok(),
            _ => throw new NotSupportedException(),
        };
    }
}

public sealed record SavePageViewRequest(
    Guid? UserId,
    string Path);

public sealed class SavePageViewRequestValidator : AbstractValidator<SavePageViewRequest>
{
    public SavePageViewRequestValidator()
    {

        this.RuleFor(r => r.Path)
            .NotEmpty()
            .NotNull();
    }
}

public record SavePageViewResult
{
    public sealed record Success() : SavePageViewResult;
}

public sealed record SavePageViewCommand(
    UserId? UserId,
    string Path)
    : IRequest<SavePageViewResult>;

internal class SavePageViewHandle(
    OutlierDbContext dbContext)
    : IRequestHandler<SavePageViewCommand, SavePageViewResult>
{
    public async Task<SavePageViewResult> Handle(
        SavePageViewCommand command,
        CancellationToken cancellationToken)
    {
        var pageView =
            new PageView(
                command.UserId,
                command.Path);

        dbContext.PageView.Add(pageView);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new SavePageViewResult.Success();
    }
}
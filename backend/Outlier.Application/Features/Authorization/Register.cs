using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;
using Outlier.Application.Entities.ValueObjects;
using Outlier.Application.Common.Extensions.LineMessaging;
using Outlier.Application.Common.Configurations;

namespace Outlier.Application.Features.Authorization.Customer;

public partial class AuthorizationController
{
    [HttpPost("register")]
    public async ValueTask<IActionResult> RegisterAsync(
       [FromForm] RegisterRequest request,
       CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new RegisterCommand(
                Entities.UserId.From(request.UserId),
                request.LineDisplayname,
                request.LinePictureUrl,
                request.FirstName,
                request.LastName,
                Tel.From(request.Tel),
                request.Consent1,
                request.Consent2),
            cancellationToken);

        return result switch
        {
            RegisterResult.Success => this.Ok(),
            RegisterResult.Notfound notFound => this.NotFound(notFound.Message),
            RegisterResult.Conflict conflict => this.Conflict(conflict.Message),
            _ => throw new NotSupportedException(),
        };
    }
}

public sealed record RegisterRequest(
    Guid UserId,
    string? LineDisplayname,
    string? LinePictureUrl,
    string FirstName,
    string LastName,
    string Tel,
    bool Consent1,
    bool Consent2);

public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        this.RuleFor(r => r.UserId)
            .NotEmpty()
            .NotNull();

        this.RuleFor(r => r.Tel)
            .NotEmpty()
            .NotNull();

        this.RuleFor(r => r.Consent1)
            .NotNull();

        this.RuleFor(r => r.Consent2)
            .NotNull();
    }
}

public record RegisterResult
{
    public sealed record Success(Guid UserId) : RegisterResult;

    public sealed record Notfound(string Message) : RegisterResult;

    public sealed record Conflict(string Message) : RegisterResult;
}

public sealed record RegisterCommand(
    UserId UserId,
    string? LineDisplayname,
    string? LinePictureUrl,
    string FirstName,
    string LastName,
    Tel Tel,
    bool Consent1,
    bool Consent2)
    : IRequest<RegisterResult>;

internal class RegisterHandle(
    OutlierDbContext dbContext,
    IPublisher publisher)
    : IRequestHandler<RegisterCommand, RegisterResult>
{
    public async Task<RegisterResult> Handle(
        RegisterCommand command,
        CancellationToken cancellationToken)
    {
        var user =
            await dbContext.User
                           .SingleOrDefaultAsync(c =>
                                c.Id == command.UserId, cancellationToken);

        if (user is null)
        {
            return new RegisterResult.Notfound("User not found");
        }

        var telCheck =
            await dbContext.User
                           .SingleOrDefaultAsync(tc =>
                                tc.Tel == command.Tel,
                                cancellationToken);

        if (telCheck is not null)
        {
            return new RegisterResult.Conflict("this tel number is already recorded");
        }

        user.Register(
            command.LineDisplayname,
            command.LinePictureUrl,
            command.FirstName,
            command.LastName,
            command.Tel,
            command.Consent1,
            command.Consent2);

        dbContext.User.Update(user);

        await dbContext.SaveChangesAsync(cancellationToken);

        await publisher.Publish(
            new RegisterLineMessagingCommand(user.Id),
            cancellationToken);

        return new RegisterResult.Success(user.Id.Value);
    }
}
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;

namespace Outlier.Application.Features.Authorization.Customer;

public partial class AuthorizationController
{
    [HttpPost("createuser")]
    public async ValueTask<IActionResult> CreateUserAsync(
       [FromForm] CreateUserRequest request,
       CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new CreateUserCommand(request.LineUserId),
            cancellationToken);

        return result switch
        {
            CreateUserResult.Success success => this.Ok(success.UserId),
            _ => throw new NotSupportedException(),
        };
    }
}

public sealed record CreateUserRequest(string LineUserId);

public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        this.RuleFor(r => r.LineUserId)
            .NotEmpty()
            .NotNull();
    }
}

public record CreateUserResult
{
    public sealed record Success(Guid UserId) : CreateUserResult;
}

public sealed record CreateUserCommand(string LineUserId)
    : IRequest<CreateUserResult>;

internal class CreateUserHandle(OutlierDbContext dbContext)
    : IRequestHandler<CreateUserCommand, CreateUserResult>
{
    public async Task<CreateUserResult> Handle(
        CreateUserCommand command,
        CancellationToken cancellationToken)
    {
        var user =
            await dbContext.User
                           .SingleOrDefaultAsync(u =>
                                u.LineUserId == LineUserId.From(command.LineUserId)
                                && !u.Cancelled,
                                cancellationToken);

        if (user is not null)
        {
            return new CreateUserResult.Success(user.Id.Value);
        }

        var newUser = new Entities.User(LineUserId.From(command.LineUserId));

        dbContext.User.Add(newUser);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new CreateUserResult.Success(newUser.Id.Value);
    }
}
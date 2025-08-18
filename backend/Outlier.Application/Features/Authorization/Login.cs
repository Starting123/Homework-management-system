using Outlier.Application.Common.Configurations;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Common.Extensions;
using Outlier.Application.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;

namespace Outlier.Application.Features.Authorization.Customer;

public partial class AuthorizationController
{
    [HttpPost("login")]
    public async ValueTask<IActionResult> LoginAsync(
       [FromForm] LoginRequest request,
       CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new LoginCommand(
                request.LineUserId,
                this.jwtConfiguration),
            cancellationToken);

        return result switch
        {
            LoginResult.Success success => this.Ok(success),
            LoginResult.Unauthorized => this.Unauthorized(),
            _ => throw new NotSupportedException(),
        };
    }
}
public sealed record LoginRequest(string LineUserId);

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        this.RuleFor(r => r.LineUserId)
            .NotEmpty()
            .NotNull();
    }
}

public record LoginResult
{
    public sealed record Success(string AccessToken, Guid UserId) : LoginResult;

    public sealed record Unauthorized() : LoginResult;
}

public sealed record LoginCommand(
    string LineUserId,
    JwtConfiguration JwtConfiguration)
    : IRequest<LoginResult>;

internal class LoginHandle(
    OutlierDbContext dbContext)
    : IRequestHandler<LoginCommand, LoginResult>
{
    public async Task<LoginResult> Handle(
        LoginCommand command,
        CancellationToken cancellationToken)
    {
        var user =
            await dbContext.User
                           .SingleOrDefaultAsync(u =>
                                u.LineUserId == LineUserId.From(command.LineUserId)
                                && !u.Cancelled,
                                cancellationToken);

        if (user is null || !user.Registered || !user.Active || user.Cancelled)
        {
            return new LoginResult.Unauthorized();
        }

        var jwtConfig = command.JwtConfiguration.User;

        var expires = DateTime.Now.AddDays(Convert.ToDouble(jwtConfig.ExpireDays));

        var accessToken =
            TokenExtension.GenerateAccessToken(
                user.Id.Value,
                jwtConfig.Secret,
                jwtConfig.Issuer,
                jwtConfig.Audience,
                expires);

        return new LoginResult.Success(accessToken, user.Id.Value);
    }
}
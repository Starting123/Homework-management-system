using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Infrastructure;
using Outlier.Application.Common.Extensions;
using Outlier.Application.Common.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Features.AuthorizationManagement;

public partial class AuthorizationManagementController
{
    [HttpPost("login")]
    public async ValueTask<IActionResult> LoginAdminAsync(
       [FromForm] LoginAdminRequest request,
       CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new LoginAdminCommand(
                this.jwtConfiguration,
                request.Username,
                request.Password),
            cancellationToken);

        return result switch
        {
            LoginAdminResult.Success success => this.Ok(success),
            LoginAdminResult.Unauthorized => this.Unauthorized(),
            LoginAdminResult.Notfound => this.NotFound(),
            _ => throw new NotSupportedException(),
        };
    }
}

public sealed record LoginAdminRequest(
    string Username,
    string Password);

public sealed class LoginAdminRequestValidator : AbstractValidator<LoginAdminRequest>
{
    public LoginAdminRequestValidator()
    {
        this.RuleFor(r => r.Username)
            .NotEmpty()
            .NotNull();

        this.RuleFor(r => r.Password)
            .NotEmpty()
            .NotNull();
    }
}

public record LoginAdminResult
{
    public sealed record Success(
        Guid Id,
        string AccessToken,
        string RefreshToken,
        long Expires) : LoginAdminResult;

    public sealed record Unauthorized() : LoginAdminResult;

    public sealed record Notfound() : LoginAdminResult;
}

public sealed record LoginAdminCommand(
    JwtConfiguration JwtConfiguration,
    string Username,
    string Password)
    : IRequest<LoginAdminResult>;

internal class LoginAdminHandle(OutlierDbContext dbContext)
    : IRequestHandler<LoginAdminCommand, LoginAdminResult>
{
    public async Task<LoginAdminResult> Handle(
        LoginAdminCommand command,
        CancellationToken cancellationToken)
    {
        var Admin =
            await dbContext.Admin
                           .SingleOrDefaultAsync(b => b.Username == command.Username, cancellationToken);
        
        if (Admin is null) {
            return new LoginAdminResult.Notfound();
        }

        if (!HashPasword.VerifyPassword(
            command.Password, 
            Admin.PasswordHash, 
            Admin.Salt))
        {
            return new LoginAdminResult.Unauthorized();
        }

        var jwtConfig = command.JwtConfiguration.Admin;

        var expires = DateTime.Now.AddDays(Convert.ToDouble(jwtConfig.ExpireDays));

        var accessToken =
            TokenExtension.GenerateAccessToken(
                Admin.Id.Value,
                jwtConfig.Secret,
                jwtConfig.Issuer,
                jwtConfig.Audience,
                expires);

        var refreshToken =
            TokenExtension.GenerateRefreshToken();

        return new LoginAdminResult.Success(
            Admin.Id.Value,
            accessToken,
            refreshToken,
            ((DateTimeOffset)expires).ToUnixTimeSeconds());
    }
}
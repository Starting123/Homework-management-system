using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Infrastructure;
using Outlier.Application.Common.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Features.AuthorizationManagement;

public partial class AuthorizationManagementController
{
    [HttpPost("create")]
    public async ValueTask<IActionResult> CreateAdminAsync(
       [FromBody] CreateAdminRequest request,
       CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new CreateAdminCommand(
                request.Username,
                request.Password),
            cancellationToken);

        return result switch
        {
            CreateAdminResult.Success success => this.Ok(success.BaId),
            CreateAdminResult.Conflict => Conflict(),
            _ => throw new NotSupportedException(),
        };
    }
}

public sealed record CreateAdminRequest(
    string Username,
    string Password);

public sealed class CreateAdminRequestValidator : AbstractValidator<CreateAdminRequest>
{
    public CreateAdminRequestValidator()
    {
        this.RuleFor(r => r.Username)
            .NotEmpty()
            .NotNull();
    }
}

public record CreateAdminResult
{
    public sealed record Success(Guid BaId) : CreateAdminResult;

    public sealed record Conflict() : CreateAdminResult;
}

public sealed record CreateAdminCommand(
    string Username,
    string Password)
    : IRequest<CreateAdminResult>;

internal class CreateAdminHandle(OutlierDbContext dbContext)
    : IRequestHandler<CreateAdminCommand, CreateAdminResult>
{
    public async Task<CreateAdminResult> Handle(
        CreateAdminCommand command,
        CancellationToken cancellationToken)
    {
        if (await dbContext.Admin.AnyAsync(a =>
            a.Username == command.Username,
            cancellationToken))
        {
            return new CreateAdminResult.Conflict();
        }

        var passwordHashResult = HashPasword.Encrypt(command.Password);

        var newAdmin = new Entities.Admin(
            command.Username,
            passwordHashResult.Hash,
            passwordHashResult.Salt);

        dbContext.Admin.Add(newAdmin);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new CreateAdminResult.Success(newAdmin.Id.Value);
    }
}
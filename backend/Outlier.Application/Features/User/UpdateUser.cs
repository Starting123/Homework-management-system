using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;
using Outlier.Application.Entities.ValueObjects;

namespace Outlier.Application.Features.User;

public partial class UserController
{
    [HttpPut]
    public async ValueTask<IActionResult> UpdateUserAsync(
       [FromForm] UpdateUserRequest request,
       CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new UpdateUserCommand(
                Entities.UserId.From(Guid.Parse(this.UserId!.Value)),
                request.FirstName!,
                request.LastName!,
                Tel.From(request.Tel!),
                request.Address!,
                ProvinceId.From(request.ProvinceId),
                DistrictId.From(request.DistrictId),
                SubDistrictId.From(request.SubDistrictId),
                ZipCode.From(request.ZipCode!)),
            cancellationToken);

        return result switch
        {
            UpdateUserResult.Success success => this.Ok(success),
            UpdateUserResult.NotFound => this.NotFound(),
            _ => throw new NotSupportedException(),
        };
    }
}

public sealed record UpdateUserRequest(
    string? FirstName,
    string? LastName,
    string? Tel,
    string? Address,
    Guid ProvinceId,
    Guid DistrictId,
    Guid SubDistrictId,
    string? ZipCode);

public sealed class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        this.RuleFor(r => r.FirstName)
            .NotEmpty()
            .NotNull();

        this.RuleFor(r => r.LastName)
            .NotEmpty()
            .NotNull();

        this.RuleFor(r => r.Tel)
            .NotEmpty()
            .NotNull();

        this.RuleFor(r => r.Address)
            .NotEmpty()
            .NotNull();

        this.RuleFor(r => r.ProvinceId)
            .NotEmpty()
            .NotNull();

        this.RuleFor(r => r.DistrictId)
            .NotEmpty()
            .NotNull();

        this.RuleFor(r => r.SubDistrictId)
            .NotEmpty()
            .NotNull();

        this.RuleFor(r => r.ZipCode)
            .NotEmpty()
            .NotNull();
    }
}

public record UpdateUserResult
{
    public sealed record Success() : UpdateUserResult;

    public sealed record NotFound() : UpdateUserResult;
}

public sealed record UpdateUserCommand(
    UserId UserId,
    string FirstName,
    string LastName,
    Tel Tel,
    string Address,
    ProvinceId ProvinceId,
    DistrictId DistrictId,
    SubDistrictId SubDistrictId,
    ZipCode ZipCode)
    : IRequest<UpdateUserResult>;

internal class UpdateUserHandle(
    OutlierDbContext dbContext)
    : IRequestHandler<UpdateUserCommand, UpdateUserResult>
{
    public async Task<UpdateUserResult> Handle(
        UpdateUserCommand command,
        CancellationToken cancellationToken)
    {
        var user =
            await dbContext.User
                           .SingleOrDefaultAsync(u =>
                                u.Id == command.UserId, cancellationToken);

        if (user is null)
        {
            return new UpdateUserResult.NotFound();
        }

        user.UpdateAddress(
            command.FirstName,
            command.LastName,
            command.Tel,
            command.Address,
            command.ProvinceId,
            command.DistrictId,
            command.SubDistrictId,
            command.ZipCode);

        dbContext.User.Update(user);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new UpdateUserResult.Success();
    }
}
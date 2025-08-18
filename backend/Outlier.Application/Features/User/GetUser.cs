

using Outlier.Application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;
using Outlier.Application.Common.Enumerations;
using Outlier.Application.Features.Reward;

namespace Outlier.Application.Features.User;

public partial class UserController
{
    [HttpGet]
    public async ValueTask<IActionResult> GetUserAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new GetUserQuery(
                Entities.UserId.From(Guid.Parse(this.UserId!.Value))),
            cancellationToken);

        return result switch
        {
            GetUserQueryResult.Success success => this.Ok(success.Data),
            GetUserQueryResult.NotFound => this.NotFound(),
            _ => throw new NotSupportedException(),
        };
    }
}

public record GetUserQueryResult
{
    public sealed record Success(dynamic Data) : GetUserQueryResult;

    public sealed record NotFound() : GetUserQueryResult;
}

public sealed record GetUserQuery(
    UserId UserId)
    : IRequest<GetUserQueryResult>;

internal sealed class GetUserHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<GetUserQuery, GetUserQueryResult>
{
    public async Task<GetUserQueryResult> Handle(
            GetUserQuery query,
            CancellationToken cancellationToken)
    {
        var user =
            await dbContext.User
                           .SingleAsync(u => u.Id == query.UserId, cancellationToken);

        if (user is null)
        {
            return new GetUserQueryResult.NotFound();
        }
        var winners = await dbContext.Winner
            .Where(w => w.UserId == user.Id && w.SendLineStatus == LineStatus.Success)
            .ToListAsync(cancellationToken);

        bool isWinnerDuo = winners.Any(w => w.TypeWinner == MessageWinnerType.mainDuo.ToString() || w.TypeWinner == MessageWinnerType.subDuo.ToString());
        bool isWinnerGroup = winners.Any(w => w.TypeWinner == MessageWinnerType.mainGroup.ToString() || w.TypeWinner == MessageWinnerType.subGroup.ToString());
        bool isWinnerConfirmDuo = winners.Any(w => w.IsConfirmedDuo == true);
        bool isWinnerConfirmGroup = winners.Any(w => w.IsConfirmedGroup == true);
        bool isConfirmFailed = winners.Any(w =>
            (w.TypeWinner == "GroupExpired" || w.TypeWinner == "DuoExpired")
            && (w.IsConfirmedDuo == false || w.IsConfirmedGroup == false));

        var mainWinner = winners.FirstOrDefault();

        int? day = null;
        string? month = null;
        string? monthEng = null;

        if (mainWinner is not null)
        {
            if (mainWinner.TypeWinner == "mainDuo" || mainWinner.TypeWinner == "mainGroup")
            {
                day = 31;
                month = "สิงหาคม";
                monthEng = "August";
            }
            else
            {
                day = 3;
                month = "กันยายน";
                monthEng = "September";
            }
        }

        return new GetUserQueryResult.Success(
        new
        {
            Id = user.Id.Value,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Tel = user.Tel?.Value,
            Address = user.Address,
            ProvinceId = user.ProvinceId.HasValue ? user.ProvinceId.Value.ToString() : null,
            DistrictId = user.DistrictId.HasValue ? user.DistrictId.Value.ToString() : null,
            SubDistrictId = user.SubDistrictId.HasValue ? user.SubDistrictId.Value.ToString() : null,
            ZipCode = user.ZipCode.HasValue ? user.ZipCode.Value.ToString() : null,
            Points = user.Points,
            IsWinnerDuo = isWinnerDuo,
            IsWinnerGroup = isWinnerGroup,
            IsConfirmedDuo = isWinnerConfirmDuo,
            IsConfirmedGroup = isWinnerConfirmGroup,
            IsConfirmed = isConfirmFailed,
            Day = day ?? null,
            Month = month ?? null,
            MonthEng = monthEng ?? null
        });
    }
}
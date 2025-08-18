using LanguageExt;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;
using Outlier.Application.Infrastructure;

namespace Outlier.Application.Features.Reward;

public partial class RewardController
{
    [HttpGet("sended-message")]
    public async ValueTask<IActionResult> GetListSendedMessageAsync(
        [FromQuery] GetListSendedMessageRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(request, cancellationToken);

        return result switch
        {
            GetListWinnerResult.Success success => this.Ok(success.Winners),
            _ => throw new NotSupportedException(),
        };
    }
}

public record GetListSendedMessageRequest(
    string WinnerType)
    : IRequest<GetListWinnerResult>;

public abstract record GetListWinnerResult
{
    public record Success(
        List<WinnerListDto> Winners) : GetListWinnerResult;
}

public record WinnerListDto(
    Guid UserId,
    string FullName,
    string WinnerType,
    bool Status);
public sealed class GetListWinnerHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<GetListSendedMessageRequest, GetListWinnerResult>
{
    public async Task<GetListWinnerResult> Handle(
        GetListSendedMessageRequest request,
        CancellationToken cancellationToken)
    {
        var winnerQuery = dbContext.Winner
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x =>
                x.SendLineStatus == LineMessageStatus.Success.ToString() &&
                ((request.WinnerType == "Duo" &&
                        (x.TypeWinner == MessageWinnerType.mainDuo.ToString() || x.TypeWinner == MessageWinnerType.subDuo.ToString()))
                    ||
                    (request.WinnerType == "Group" &&
                        (x.TypeWinner == MessageWinnerType.mainGroup.ToString() || x.TypeWinner == MessageWinnerType.subGroup.ToString()))
                )
            );

        var response = await winnerQuery
            .Select(x => new WinnerListDto(
                x.UserId.Value,
                $"{x.User.FirstName} {x.User.LastName}",
                x.TypeWinner!,
                x.IsConfirmedDuo ?? x.IsConfirmedGroup ?? false))
            .ToListAsync(cancellationToken);

        return new GetListWinnerResult.Success(response);
    }
}
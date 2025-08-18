using Hangfire;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Common.Extensions.LineMessaging;
using Outlier.Application.Entities;
using Outlier.Application.Infrastructure;
using Microsoft.Extensions.Logging;

namespace Outlier.Application.Features.Reward;

public partial class RewardController
{
    [HttpPost("send")]
    public async ValueTask<IActionResult> SendMessageSignedbookAsync(
      [FromBody] SendMessageSignedbookRequest request,
      CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
      new SendMessageSignedbookCommand(
          request.UserId,
          request.Key),
      cancellationToken);

        return result switch
        {
            SendMessageSignedbookResult.Ok => this.Ok(),
            SendMessageSignedbookResult.NotFound => this.NotFound(),
            SendMessageSignedbookResult.UnAuthorized => this.Unauthorized(),
            _ => throw new NotSupportedException(),
        };
    }

}

public record SendMessageSignedbookRequest(
    UserId[] UserId,
    string Key);
public record SendMessageSignedbookResult
{
    public record Ok() : SendMessageSignedbookResult;
    public record NotFound() : SendMessageSignedbookResult;
    public record UnAuthorized() : SendMessageSignedbookResult;
}
public record SendMessageSignedbookCommand(
    UserId[] UserId,
    string Key)
    : IRequest<SendMessageSignedbookResult>;

internal sealed class SendMessageSignedbookHandler(
    OutlierDbContext dbContext,
    IPublisher publisher,
    ILogger<SendMessageSignedbookHandler> logger)
    : IRequestHandler<SendMessageSignedbookCommand, SendMessageSignedbookResult>
{
    public async Task<SendMessageSignedbookResult> Handle(
        SendMessageSignedbookCommand request,
        CancellationToken cancellationToken)
    {

        var winners = await dbContext.Winner
            .Where(x => request.UserId.Contains(x.UserId) && x.SendLineStatus == "Pending")
            .ToListAsync(cancellationToken);

        foreach (var winner in winners)
        {
            winner.UpdateLineStatus("Success");
            dbContext.Winner.Update(winner);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var customerIds = winners.Select(w => w.UserId).ToArray();

        var mainTime = new DateTimeOffset(2025, 7, 31, 18, 00, 0, TimeSpan.FromHours(7));

        var subTime = new DateTimeOffset(2025, 9, 3, 23, 59, 59, TimeSpan.FromHours(7));

        var mainWinnerHangFire = mainTime.UtcDateTime;

        // Debug: ดูเวลาที่แท้จริง
        logger.LogWarning($"MainTime Local: {mainTime}");
        logger.LogWarning($"MainTime UTC: {mainWinnerHangFire}");
        logger.LogWarning($"Current UTC: {DateTime.UtcNow}");
        logger.LogWarning($"Current Local: {DateTime.Now}");

        var subWinnerHangFire = subTime.UtcDateTime;

        if (request.Key == MessageWinnerType.mainDuo.ToString() || request.Key == MessageWinnerType.subDuo.ToString())
        {
            await publisher.Publish(
                new CongratulationsLineMessagingCommand(customerIds, request.Key == MessageWinnerType.mainDuo.ToString() ? 2 : 5),
                cancellationToken);

            BackgroundJob.Schedule<INotificationHandler<ConfirmedExpiredLineMessagingCommand>>(
                x => x.Handle(new ConfirmedExpiredLineMessagingCommand(customerIds), cancellationToken),
                request.Key == MessageWinnerType.mainDuo.ToString() ? mainWinnerHangFire : subWinnerHangFire);

        }
        else if (request.Key == MessageWinnerType.mainGroup.ToString() || request.Key == MessageWinnerType.subGroup.ToString())
        {
            await publisher.Publish(
                new CongratulationsGroupLineMessagingCommand(customerIds, request.Key == MessageWinnerType.mainGroup.ToString() ? 2 : 5),
                cancellationToken);

            BackgroundJob.Schedule<INotificationHandler<ConfirmedGroupExpiredLineMessagingCommand>>(
                x => x.Handle(new ConfirmedGroupExpiredLineMessagingCommand(customerIds), cancellationToken),
                request.Key == MessageWinnerType.mainGroup.ToString() ? mainWinnerHangFire : subWinnerHangFire);
        }
        return new SendMessageSignedbookResult.Ok();
    }
}
public enum MessageWinnerType
{
    mainDuo,
    mainGroup,
    subDuo,
    subGroup,

}
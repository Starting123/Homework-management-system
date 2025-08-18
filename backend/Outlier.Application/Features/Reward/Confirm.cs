using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Common.Constants;
using Outlier.Application.Common.Extensions.LineMessaging;
using Outlier.Application.Entities;
using Outlier.Application.Infrastructure;

namespace Outlier.Application.Features.Reward;

public partial class RewardController
{
    [HttpPost("confirm")]
    [Authorize(AuthenticationSchemes = AuthenticationSchemes.User)]
    public async ValueTask<IActionResult> ConfirmAsync(
        [FromBody] ConfirmRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(request, cancellationToken);

        return result switch
        {
            ConfirmResult.Success => this.Ok("ยืนยันสิทธิ์สำเร็จ"),
            ConfirmResult.NotFound notFound => this.NotFound(notFound.Msg),
            ConfirmResult.Failure failure => this.BadRequest(failure.Message),
            ConfirmResult.Conflict => this.Conflict(),
            _ => throw new NotSupportedException(),
        };
    }
}
public record ConfirmRequest(
    Guid UserId,
    bool? IsConfirmedDuo,
    bool? IsConfirmedGroup)
    : IRequest<ConfirmResult>;

public abstract record ConfirmResult
{
    public record Success() : ConfirmResult;
    public record NotFound(string Msg) : ConfirmResult;
    public record Failure(string Message) : ConfirmResult;
    public record Conflict(string Msg) : ConfirmResult;
}
public sealed class ConfirmHandler(
    OutlierDbContext dbContext, IPublisher publisher)
    : IRequestHandler<ConfirmRequest, ConfirmResult>
{
    public async Task<ConfirmResult> Handle(
        ConfirmRequest request,
        CancellationToken cancellationToken)
    {
        var userId = Entities.UserId.From(request.UserId);

        if (await dbContext.Winner
            .AnyAsync(x => x.UserId == userId && (x.IsConfirmedDuo == true || x.IsConfirmedGroup == true), cancellationToken))
        {
            return new ConfirmResult.Conflict("คุณได้ยืนยันสิทธิ์ไปแล้ว");
        }

        var winner = await dbContext.Winner
            .Where(x => x.UserId == userId)
            .FirstOrDefaultAsync(cancellationToken);

        if (winner is null)
        {
            return new ConfirmResult.NotFound("คุณไม่ใช่ผู้โชคดี");
        }
        if (winner.SendLineStatus == LineStatus.Failed)
        {
            return new ConfirmResult.Failure("คุณไม่ยืนยันสิทธิ์ตามเวลาที่กำหนด");
        }

        if (request.IsConfirmedDuo == true)
        {
            winner.ConfirmDuo();
        }
        else if (request.IsConfirmedGroup == true)
        {
            winner.ConfirmGroup();
        }

        dbContext.Winner.Update(winner);

        await dbContext.SaveChangesAsync(cancellationToken);
        if (request.IsConfirmedDuo == true)
        {
            await publisher.Publish(
                new SuccessConfirmLineMessagingCommand(winner.UserId),
                cancellationToken);
        }
        else if (request.IsConfirmedGroup == true)
        {
            await publisher.Publish(
                new SuccessConfirmGroupLineMessagingCommand(winner.UserId),
                cancellationToken);
        }

        return new ConfirmResult.Success();
    }
}
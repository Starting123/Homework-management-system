using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;
using Outlier.Application.Entities.ValueObjects;
using Outlier.Application.Infrastructure;

namespace Outlier.Application.Features.Reward;

public partial class RewardController
{
    [HttpGet]
    public async Task<IActionResult> GetCustomerLuckyDrawn(
        [FromQuery] string type,
        CancellationToken cancellationToken)
    {
        var result = await this.Mediator.Send(
            new GetCustomerLuckyDrawnReq(type)
            , cancellationToken);

        return result switch
        {
            GetCustomerLuckyDrawnQueryResult.Success success => Ok(success.Data),
            GetCustomerLuckyDrawnQueryResult.NotFound _ => NotFound(),
            GetCustomerLuckyDrawnQueryResult.Failure failure => BadRequest(failure.Message),
            _ => throw new InvalidOperationException("Unexpected result type")
        };
    }

}

public record GetCustomerLuckyDrawnReq(
    string Type
)
    : IRequest<GetCustomerLuckyDrawnQueryResult>;

public record GetCustomerLuckyDrawnRes(
    UserId UserId,
    string FirstName,
    string LastName,
    Tel? Tel,
    string LineDisplayName);

public abstract record GetCustomerLuckyDrawnQueryResult
{
    public record Success(List<GetCustomerLuckyDrawnRes> Data) : GetCustomerLuckyDrawnQueryResult;

    public record NotFound() : GetCustomerLuckyDrawnQueryResult;

    public record Failure(string Message) : GetCustomerLuckyDrawnQueryResult;
}

public sealed class GetCustomerLuckyDrawnHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<GetCustomerLuckyDrawnReq, GetCustomerLuckyDrawnQueryResult>
{
    public async Task<GetCustomerLuckyDrawnQueryResult> Handle(
        GetCustomerLuckyDrawnReq request,
        CancellationToken cancellationToken)
    {

        return new GetCustomerLuckyDrawnQueryResult.Success(await dbContext.Winner
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => x.SendLineStatus == "Pending" && x.TypeWinner == request.Type)
            .Select(x => new GetCustomerLuckyDrawnRes(
                x.UserId,
                x.User.FirstName!,
                x.User.LastName!,
                x.User.Tel ?? null,
                x.User.LineDisplayName!))
            .ToListAsync(cancellationToken));
    }
}
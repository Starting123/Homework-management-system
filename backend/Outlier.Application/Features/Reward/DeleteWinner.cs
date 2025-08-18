using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;
using Outlier.Application.Infrastructure;

namespace Outlier.Application.Features.Reward;

public partial class RewardController
{
    [HttpDelete("{UserId:guid}")]
    public async ValueTask<IActionResult> DeleteCustomerLuckyDrawnAsync(
        Guid UserId,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new DeleteCustomerLuckyDrawnReq(UserId),
            cancellationToken);

        return result switch
        {
            DeleteCustomerLuckyDrawnQueryResult.NotFound => this.NotFound(),
            DeleteCustomerLuckyDrawnQueryResult.Success => this.Ok(),
            DeleteCustomerLuckyDrawnQueryResult.Failure failure => this.BadRequest(failure.Message),
            _ => throw new NotSupportedException(),
        };
    }
}

public record DeleteCustomerLuckyDrawnReq(
    Guid UserId)
    : IRequest<DeleteCustomerLuckyDrawnQueryResult>;

public abstract record DeleteCustomerLuckyDrawnQueryResult
{
    public record Success() : DeleteCustomerLuckyDrawnQueryResult;
    public record NotFound() : DeleteCustomerLuckyDrawnQueryResult;
    public record Failure(string Message) : DeleteCustomerLuckyDrawnQueryResult;
}

public sealed class DeleteCustomerLuckyDrawnHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<DeleteCustomerLuckyDrawnReq, DeleteCustomerLuckyDrawnQueryResult>
{
    public async Task<DeleteCustomerLuckyDrawnQueryResult> Handle(
     DeleteCustomerLuckyDrawnReq request,
     CancellationToken cancellationToken)
    {
        var userId = Entities.UserId.From(request.UserId);

        var customer = await dbContext.Winner
            .Where(x => x.UserId == userId)
            .Include(x => x.User)
            .FirstOrDefaultAsync(cancellationToken);

        if (customer is null)
        {
            return new DeleteCustomerLuckyDrawnQueryResult.NotFound();
        }

        if (customer.User != null)
        {
            dbContext.Winner.Remove(customer);
        }
        else
        {
            return new DeleteCustomerLuckyDrawnQueryResult.NotFound();
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return new DeleteCustomerLuckyDrawnQueryResult.Success();
    }
}
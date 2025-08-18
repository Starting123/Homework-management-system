// using MassTransit;
// using MediatR;
// using Microsoft.EntityFrameworkCore;
// using Outlier.Application.Features.Redeem;
// using Outlier.Application.Infrastructure;
// using Outlier.Application.Entities;
// using Outlier.Application.Common.Extensions.LineMessaging;
// using Outlier.Application.Entities.ValueObjects;
// using Outlier.Application.Common.Constants;
// using Outlier.Application.Common.Enumerations;
// using Microsoft.Extensions.Caching.Memory;
//
// namespace Outlier.Application.Consumers;
//
// public record RedeemTripResponse {
//     public RedeemTripResult Result { get; init; }
// }
//
// public class RedeemTripConsumer(
//     OutlierDbContext dbContext,
//     IMemoryCache memoryCache,
//     IPublisher publisher
//     )
//     : IConsumer<RedeemTripCommand>
// {
//     public async Task Consume(
//         ConsumeContext<RedeemTripCommand> context)
//     {
//         var command = context.Message;
//
//         var user =
//             await dbContext.User
//                            .SingleOrDefaultAsync(u => u.Id == command.UserId, context.CancellationToken);
//
//         if (user is null)
//         {
//             await context.RespondAsync<RedeemTripResult>(new RedeemTripResult.NotFound());
//             return;
//         }
//
//         var reward =
//             await dbContext.Reward
//                            .SingleOrDefaultAsync(r =>
//                                 r.Id == command.RewardId,
//                                 context.CancellationToken);
//
//         if (reward is null)
//         {
//             await context.RespondAsync<RedeemTripResult>(new RedeemTripResult.NotFound());
//             return;
//         }
//
//         var quantity = 1;
//
//         var latestSequence = 
//             await dbContext.RedeemTrip
//                            .OrderByDescending(rt => rt.Sequence)
//                            .Select(rt => rt.Sequence)
//                            .FirstOrDefaultAsync(context.CancellationToken);
//
//         var sequence = latestSequence + 1;
//
//         var requiredPoints = reward.RequiredPoint.Value;
//
//         if (requiredPoints > user.Points.Value)
//         {
//             await context.RespondAsync<RedeemTripResult>(new RedeemTripResult.Bad("คะแนนไม่เพียงพอ"));
//             return;
//         }
//
//         var redeemedTripAmount =
//             await dbContext.RedeemTrip
//                            .Where(rt => rt.Redeem.UserId == user.Id)
//                            .CountAsync(context.CancellationToken);
//         
//         if (redeemedTripAmount >= reward.LimitPerUser)
//         {
//             await context.RespondAsync<RedeemTripResult>(new RedeemTripResult.Bad("ไม่สามารถแลกรางวัลนี้ได้ เนื่องจากคุณได้แลกครบตามจำนวนโควต้าแล้ว"));
//             return;
//         }
//
//         var totalBurnPoints = requiredPoints * quantity;
//
//         var redeemTripCheck = 
//             await dbContext.RedeemTrip
//                            .CountAsync(context.CancellationToken);
//
//         try{
//             var redeem = new Redeem(
//                 user.Id, 
//                 reward.Id,
//                 Point.From(totalBurnPoints),
//                 reward.Type, 
//                 quantity);
//
//             dbContext.Redeem.Add(redeem);
//
//             await dbContext.SaveChangesAsync(context.CancellationToken);
//
//             if (redeemTripCheck < 15)
//             {
//                 redeem.RedeemTripSuccess();
//
//                 dbContext.Redeem.Update(redeem);
//
//             } else if(redeemTripCheck >= 15 && redeemTripCheck < 30)
//             {
//                 redeem.RedeemTripReserve();
//
//                 dbContext.Redeem.Update(redeem);
//             } else
//             {
//                 redeem.RedeemTripFailed();
//
//                 var cacheEntryOptions = new MemoryCacheEntryOptions();
//
//                 var cacheValue = "TripFull";
//
//                 memoryCache.Set(CacheKey.TripFull, cacheValue, cacheEntryOptions);
//
//                 dbContext.Redeem.Update(redeem);
//             }
//
//             user.BurnPoint(Point.From(totalBurnPoints));
//
//             dbContext.User.Update(user);
//
//             var redeemTrip = new RedeemTrip(redeem.Id, sequence);
//
//             dbContext.RedeemTrip.Add(redeemTrip);
//
//             var pointHistory = new PointHistory(user.Id);
//
//             pointHistory.RedeemPointHistory(Point.From(totalBurnPoints), PointHistoryConstant.RedeemTrip);
//
//             dbContext.PointHistory.Add(pointHistory);
//
//             await dbContext.SaveChangesAsync(context.CancellationToken);
//
//             await publisher.Publish(
//                 new RedeemRewardTripLineMessagingCommand(redeem.Id),
//                 context.CancellationToken);
//
//             await context.RespondAsync<RedeemTripResult>(new RedeemTripResult.Success(redeem.RedeemStatus.ToString()));
//             return;
//
//         } catch (Exception) {
//             throw;
//         }
//     }
// }
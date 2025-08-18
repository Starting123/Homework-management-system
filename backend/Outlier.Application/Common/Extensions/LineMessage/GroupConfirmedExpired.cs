using System.Text;
using Line.Messaging;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Outlier.Application.Common.Configurations;
using Outlier.Application.Entities;
using Outlier.Application.Infrastructure;
using System.Text.Json;
using Outlier.Application.Features.Reward;

namespace Outlier.Application.Common.Extensions.LineMessaging;

public record ConfirmedGroupExpiredLineMessagingCommand(UserId[] UserId) : INotification;

internal sealed class ConfirmedGroupExpiredLineMessagingHandler
    : INotificationHandler<ConfirmedGroupExpiredLineMessagingCommand>
{
    private readonly OutlierDbContext dbContext;
    private readonly ClientConfiguration clientConfiguration;
    private readonly LineConfiguration lineConfiguration;
    private readonly IPublisher publisher;


    public ConfirmedGroupExpiredLineMessagingHandler(
        OutlierDbContext dbContext,
        IOptions<ClientConfiguration> clientConfiguration,
        IOptions<LineConfiguration> lineConfiguration,
        IPublisher publisher)
    {
        this.dbContext = dbContext;
        this.clientConfiguration = clientConfiguration.Value;
        this.lineConfiguration = lineConfiguration.Value;
        this.publisher = publisher;
    }

    public async Task Handle(ConfirmedGroupExpiredLineMessagingCommand command, CancellationToken cancellationToken)
    {

        var user =
            await dbContext.User.Where(u => command.UserId.Contains(u.Id))
                           .ToListAsync();


        var topic = $"หมดเวลายืนยันสิทธิ์\nConfirmation period expired";
        var thaiBody = "ยืนยันสิทธิ์ไม่สำเร็จ\nเนื่องจากไม่ได้กดยืนยันสิทธิ์ในระยะเวลาที่กำหนด\n";
        var endBody = "Unable to confirm your claim as the \nconfirmation period has expired";
        var detail =
            new StringBuilder()
                .AppendLine(thaiBody)
                .AppendLine(endBody)
                .ToString();

        var lineMessagingClient = new LineMessagingClient(this.lineConfiguration.ChannelAccessToken);

        try
        {

            await dbContext.SaveChangesAsync(cancellationToken);

            var container = new BubbleContainer();
            container.Body = new BoxComponent();
            container.Body.Layout = BoxLayout.Vertical;
            container.Body.Flex = 0;

            container.Body.Contents.Add(new TextComponent()
            {
                Text = topic,
                Size = ComponentSize.Md,
                Margin = Spacing.Xs,
                Color = this.lineConfiguration.Theme.PrimaryColor,
                Weight = Weight.Bold,
                Wrap = true
            });

            container.Body.Contents.Add(new SeparatorComponent()
            {
                Margin = Spacing.Xl
            });

            container.Body.Contents.Add(new TextComponent()
            {
                Text = detail,
                Size = ComponentSize.Sm,
                Margin = Spacing.Xl,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Wrap = true,
            });

            var bubble = new FlexMessage(topic)
            {
                Contents = container,
            };
            var userNotConfirm = await dbContext.Winner
                               .Include(x => x.User)
                               .Where(x => command.UserId.Contains(x.UserId)
                               && x.IsConfirmedGroup == false
                               || x.IsConfirmedGroup == null
                                && (x.TypeWinner == MessageWinnerType.mainGroup.ToString()
                                || x.TypeWinner == MessageWinnerType.subGroup.ToString()))
                               .ToListAsync(cancellationToken);

            foreach (var data in userNotConfirm)
            {
                var lineMessage = new LineMessage(
                    data.User.Id,
                    data.User.LineUserId,
                    topic,
                    detail,
                    JsonSerializer.Serialize(bubble));

                try
                {
                    await lineMessagingClient.PushMessageAsync(data.User.LineUserId.Value, new FlexMessage[] { bubble });
                    lineMessage.Success();
                    data.UpdateTypeWinner("GroupExpired");
                    dbContext.Winner.Update(data);
                }
                catch (Exception)
                {
                    lineMessage.Fail();
                }
                finally
                {
                    dbContext.LineMessage.Add(lineMessage);
                }

                data.UpdateLineStatus(LineStatus.Failed);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending message: {ex.Message}");
        }
        finally
        {
            lineMessagingClient.Dispose();
        }
    }
}
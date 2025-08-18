using System.Text;
using Line.Messaging;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Outlier.Application.Common.Configurations;
using Outlier.Application.Common.Exceptions;
using Outlier.Application.Common.Helper;
using Outlier.Application.Entities;
using Outlier.Application.Infrastructure;
using System.Text.Json;

namespace Outlier.Application.Common.Extensions.LineMessaging;

public record ReceiptSubmitLineMessagingCommand(ReceiptId ReceiptId) : INotification;

internal sealed class ReceiptSubmitLineMessagingHandler
    : INotificationHandler<ReceiptSubmitLineMessagingCommand>
{
    private readonly OutlierDbContext dbContext;
    private readonly ClientConfiguration clientConfiguration;
    private readonly LineConfiguration lineConfiguration;
    private readonly IPublisher publisher;


    public ReceiptSubmitLineMessagingHandler(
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

    public async Task Handle(ReceiptSubmitLineMessagingCommand command, CancellationToken cancellationToken)
    {
        var receipt =
            await dbContext.Receipt
                           .Include(auditInfoEntity => auditInfoEntity.AuditInfo)
                           .Include(r => r.Store)
                           .SingleAsync(r =>
                                   r.Id == command.ReceiptId,
                               cancellationToken);

        var user =
            await dbContext.User
                           .SingleAsync(u =>
                                u.Id == receipt.UserId,
                                cancellationToken);

        var topic = "ใบเสร็จอยู่ระหว่างการตรวจสอบ\nWe have received your receipt";
        var description = $"แอดมินจะดำเนินการตรวจสอบ ภายใน 24-48 ชั่วโมง ในเวลาทำการ / Checking process will take 24-48 hours\n";
        var activity = "Activity: Omo Plus Scent Wonder";
        var store = $"Store: {receipt.Store.Name}";
        var dateTimeDetail = $"Date and time: {DateTimeHelper.ConvertWithTimeZone(receipt.AuditInfo.CreatedAt.DateTime)}";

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
                Text = description,
                Size = ComponentSize.Sm,
                Margin = Spacing.Xl,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Wrap = true,
            });

            container.Body.Contents.Add(new TextComponent()
            {
                Text = activity,
                Size = ComponentSize.Sm,
                Margin = Spacing.Xs,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Wrap = true,
            });

            container.Body.Contents.Add(new TextComponent()
            {
                Text = store,
                Size = ComponentSize.Sm,
                Margin = Spacing.Xs,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Wrap = true,
            });

            container.Body.Contents.Add(new TextComponent()
            {
                Text = dateTimeDetail,
                Size = ComponentSize.Sm,
                Margin = Spacing.Xs,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Wrap = true,
            });

            var newUri = new Uri($"{clientConfiguration.Url}{clientConfiguration.Path.ReceiptHistory}");

            container.Body.Contents.Add(new ButtonComponent()
            {
                Action = new UriTemplateAction("Upload history", newUri.AbsoluteUri),
                Style = ButtonStyle.Primary,
                Color = this.lineConfiguration.Theme.PrimaryColor,
                Height = ButtonHeight.Sm,
                Margin = Spacing.Xl
            });

            var bubble = new FlexMessage(topic)
            {
                Contents = container,
            };

            var lineMessage = new LineMessage(
                user.Id,
                user.LineUserId,
                topic,
                $"{description}\n{activity}\n{store}\n{dateTimeDetail}",
                JsonSerializer.Serialize(bubble));

            try
            {
                await lineMessagingClient.PushMessageAsync(user.LineUserId.Value, new FlexMessage[] { bubble });
                lineMessage.Success();
            }
            catch (Exception)
            {
                lineMessage.Fail();
                throw;
            }
            finally
            {
                dbContext.LineMessage.Add(lineMessage);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

        }
        catch (Exception ex)
        {

            if (ex is ExceptionWithDetail exWithDetail)
            {
                await this.publisher.Publish(
                    new WriteErrorWithDetailLogCommand(exWithDetail),
                    cancellationToken);
            }
            else
            {
                await this.publisher.Publish(
                    new WriteErrorLogCommand(ex),
                    cancellationToken);
            }
        }
        finally
        {
            lineMessagingClient.Dispose();
        }
    }
}
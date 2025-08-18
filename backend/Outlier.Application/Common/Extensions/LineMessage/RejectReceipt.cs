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

public record RejectReceiptLineMessagingCommand(ReceiptId ReceiptId) : INotification;

internal sealed class RejectReceiptLineMessagingHandler
    : INotificationHandler<RejectReceiptLineMessagingCommand>
{
    private readonly OutlierDbContext dbContext;
    private readonly ClientConfiguration clientConfiguration;
    private readonly LineConfiguration lineConfiguration;
    private readonly IPublisher publisher;


    public RejectReceiptLineMessagingHandler(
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

    public async Task Handle(RejectReceiptLineMessagingCommand command, CancellationToken cancellationToken)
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

        var topic = $"ใบเสร็จไม่ได้รับการอนุมัติ\nYour receipt is rejected";
        var activity = $"Activity: Omo Plus Scent Wonder";
        var receiptNo = $"Receipt no.: {receipt.ReceiptNo}";
        var store = $"Store: {receipt.Store.Name}";
        var dateTimeDetail = $"Date and time: {DateTimeHelper.ConvertWithTimeZone(receipt.AuditInfo.CreatedAt.DateTime)}";
        var remark = $"Reject reason: {receipt.OtherRemark ?? receipt.Remark.Name}";
        var detail =
            new StringBuilder()
                .AppendLine(activity)
                .AppendLine(receiptNo)
                .AppendLine(store)
                .AppendLine(dateTimeDetail)
                .ToString();

        var lineMessagingClient = new LineMessagingClient(this.lineConfiguration.ChannelAccessToken);

        try
        {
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
            container.Body.Contents.Add(new TextComponent()
            {
                Text = remark,
                Size = ComponentSize.Sm,
                Margin = Spacing.Xl,
                Weight = Weight.Bold,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Wrap = true,
            });

            var newUri = new Uri($"{clientConfiguration.Url}receipt?id={receipt.Id.Value.ToString()}&remark={receipt.OtherRemark ?? receipt.Remark.Name}");

            container.Body.Contents.Add(new ButtonComponent()
            {
                Action = new UriTemplateAction("Edit receipt", newUri.AbsoluteUri),
                Style = ButtonStyle.Primary,
                Color = this.lineConfiguration.Theme.PrimaryColor,
                Height = ButtonHeight.Sm,
                Margin = Spacing.Xl
            });

            var bubble = new FlexMessage(topic)
            {
                Contents = container,
            };

            // Create LineMessage record for logging
            var lineMessage = new LineMessage(
                user.Id,
                user.LineUserId,
                topic,
                $"{activity}\n{receiptNo}\n{store}\n{dateTimeDetail}\n{remark}",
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
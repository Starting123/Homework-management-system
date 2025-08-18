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

public record RegisterLineMessagingCommand(UserId UserId) : INotification;

internal sealed class RegisterLineMessagingHandler
    : INotificationHandler<RegisterLineMessagingCommand>
{
    private readonly OutlierDbContext dbContext;
    private readonly ClientConfiguration clientConfiguration;
    private readonly LineConfiguration lineConfiguration;
    private readonly IPublisher publisher;

    public RegisterLineMessagingHandler(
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

    public async Task Handle(RegisterLineMessagingCommand command, CancellationToken cancellationToken)
    {

        var user =
            await dbContext.User
                           .SingleAsync(u =>
                                u.Id == command.UserId,
                                cancellationToken);

        var topic = $"ลงทะเบียนสำเร็จ";
        var detail = $"ลงทะเบียนกิจกรรมสำเร็จ\nRegister successfully";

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

            var newUri = new Uri($"{clientConfiguration.Url}receipt");

            container.Body.Contents.Add(new ButtonComponent()
            {
                Action = new UriTemplateAction("Upload receipt", newUri.AbsoluteUri),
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
                detail,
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
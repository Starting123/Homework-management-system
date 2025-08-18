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

public record CongratulationsGroupLineMessagingCommand(UserId[] UserId, int Number) : INotification;

internal sealed class CongratulationsGroupLineMessagingHandler
    : INotificationHandler<CongratulationsGroupLineMessagingCommand>
{
    private readonly OutlierDbContext dbContext;
    private readonly ClientConfiguration clientConfiguration;
    private readonly LineConfiguration lineConfiguration;
    private readonly IPublisher publisher;


    public CongratulationsGroupLineMessagingHandler(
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

    public async Task Handle(CongratulationsGroupLineMessagingCommand command, CancellationToken cancellationToken)
    {

        var user =
            await dbContext.User.Where(u => command.UserId.Contains(u.Id))
                .Include(u => u.Winner)
                .Where(u => u.Winner!.IsConfirmedGroup != true)
                .ToListAsync();

        var topic = "ยินดีด้วยคุณคือผู้โชคดี\nCongratulations";
        var thaiBody1 = "ขอแสดงความยินดีด้วย คุณคือผู้โชคดี\nได้รับสิทธิ์เข้าร่วมกิจกรรม Omo Plus Scent Wonder และรับรางวัลถ่ายภาพกลุ่ม 10:2 ร่วมกับเพิร์ธและแซนต้า";
        var thaiStepTitle = "กรุณาทำตามขั้นตอนต่อไปนี้เพื่อยืนยันสิทธิ์";
        var thaiStep1 = "1. กดปุ่ม \"Confirm\" ด้านล่าง เพื่อเข้าสู่หน้าเว็บยืนยันสิทธิ์";
        var thaiStep2 = "2. กรอกข้อมูลติดต่อ และกดปุ่มยืนยันสิทธิ์";
        var thaiStep3 = "3. ระบบจะแจ้งว่ายืนยันสิทธิ์สำเร็จ\n";
        var thaiDeadline = "กรุณายืนยันสิทธิ์ ภายใน";
        var thaidedline = "วันที่ 31 สิงหาคม 2568 เวลา 23:59 น.\n";

        var engBody1 = "Congratulations! You are the lucky winner to join the Omo Plus Scent Wonder event and receive a 10-on-2 group photo reward with Pert and Santa.";
        var engStepTitle = "Please follows the steps to confirm";
        var engStep1 = "1. Click \"Confirm\" below to open the confirmation page";
        var engStep2 = "2. Review your reward and click \"Confirm the Right\"";
        var engStep3 = "3. The system will notify you once the confirmation is successful.\n";
        var engDeadlineText = "Please confirm your participation within";
        var engDeadlineTime = "31 August 2025 at 23:59 PM.";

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
                Size = ComponentSize.Lg,
                Color = this.lineConfiguration.Theme.PrimaryColor,
                Weight = Weight.Bold,
                Wrap = true
            });

            container.Body.Contents.Add(new SeparatorComponent()
            {
                Margin = Spacing.Md
            });

            container.Body.Contents.Add(new TextComponent()
            {
                Text = thaiBody1,
                Size = ComponentSize.Sm,
                Margin = Spacing.Lg,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Weight = Weight.Bold,
                Wrap = true,
            });

            container.Body.Contents.Add(new TextComponent()
            {
                Text = thaiStepTitle,
                Size = ComponentSize.Sm,
                Margin = Spacing.Md,
                Weight = Weight.Bold,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Wrap = true,
            });
            container.Body.Contents.Add(new TextComponent()
            {
                Text = thaiStep1,
                Size = ComponentSize.Sm,
                Margin = Spacing.Xs,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Weight = Weight.Regular,
                Wrap = true,
            });
            container.Body.Contents.Add(new TextComponent()
            {
                Text = thaiStep2,
                Size = ComponentSize.Sm,
                Margin = Spacing.Xs,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Weight = Weight.Regular,
                Wrap = true,
            });
            container.Body.Contents.Add(new TextComponent()
            {
                Text = thaiStep3,
                Size = ComponentSize.Sm,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Weight = Weight.Regular,
                Wrap = true,
            });

            container.Body.Contents.Add(new TextComponent()
            {
                Text = thaiDeadline,
                Size = ComponentSize.Sm,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Wrap = true,
            });
            container.Body.Contents.Add(new TextComponent()
            {
                Text = thaidedline,
                Size = ComponentSize.Sm,
                Weight = Weight.Bold,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Wrap = true,
            });


            container.Body.Contents.Add(new TextComponent()
            {
                Text = engBody1,
                Size = ComponentSize.Sm,
                Margin = Spacing.Lg,
                Weight = Weight.Bold,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Wrap = true,
            });

            container.Body.Contents.Add(new TextComponent()
            {
                Text = engStepTitle,
                Size = ComponentSize.Sm,
                Margin = Spacing.Md,
                Weight = Weight.Bold,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Wrap = true,
            });
            container.Body.Contents.Add(new TextComponent()
            {
                Text = engStep1,
                Size = ComponentSize.Sm,
                Margin = Spacing.Xs,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Weight = Weight.Regular,
                Wrap = true,
            });
            container.Body.Contents.Add(new TextComponent()
            {
                Text = engStep2,
                Size = ComponentSize.Sm,
                Margin = Spacing.Xs,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Weight = Weight.Regular,
                Wrap = true,
            });
            container.Body.Contents.Add(new TextComponent()
            {
                Text = engStep3,
                Size = ComponentSize.Sm,
                Margin = Spacing.Xs,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Weight = Weight.Regular,
                Wrap = true,
            });

            container.Body.Contents.Add(new TextComponent()
            {
                Text = engDeadlineText,
                Size = ComponentSize.Sm,
                Weight = Weight.Regular,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Wrap = true,
            });
            container.Body.Contents.Add(new TextComponent()
            {
                Text = engDeadlineTime,
                Size = ComponentSize.Sm,
                Weight = Weight.Bold,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Wrap = true,
            });


            var newUri = new Uri($"{clientConfiguration.Url}confirmgroup");
            container.Body.Contents.Add(new ButtonComponent()
            {
                Action = new UriTemplateAction("Confirm", newUri.AbsoluteUri),
                Style = ButtonStyle.Primary,
                Color = this.lineConfiguration.Theme.PrimaryColor,
                Height = ButtonHeight.Sm,
                Margin = Spacing.Xxl
            });

            var bubble = new FlexMessage(topic)
            {
                Contents = container,
            };


            foreach (var data in user)
            {
                var lineMessage = new LineMessage(
                    data.Id,
                    data.LineUserId,
                    topic,
                    $"{thaiBody1}\n{thaiStepTitle}\n{thaiStep1}\n{thaiStep2}\n{thaiStep3}\n{thaiDeadline}\n{engBody1}\n{engStepTitle}\n{engStep1}\n{engStep2}\n{engStep3}\n{engDeadlineTime}",
                    JsonSerializer.Serialize(bubble));

                try
                {
                    await lineMessagingClient.PushMessageAsync(data.LineUserId.Value, new FlexMessage[] { bubble });
                    lineMessage.Success();
                    data.Winner!.UpdateTypeWinner(command.Number == 2 ? MessageWinnerType.mainGroup.ToString() : MessageWinnerType.subGroup.ToString());
                    dbContext.Winner.Update(data.Winner);
                }
                catch (Exception)
                {
                    lineMessage.Fail();
                }
                finally
                {
                    dbContext.LineMessage.Add(lineMessage);
                }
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
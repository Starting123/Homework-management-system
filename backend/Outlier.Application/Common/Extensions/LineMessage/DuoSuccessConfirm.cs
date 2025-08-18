using System.Text;
using Line.Messaging;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Outlier.Application.Common.Configurations;
using Outlier.Application.Entities;
using Outlier.Application.Infrastructure;
using System.Text.Json;

namespace Outlier.Application.Common.Extensions.LineMessaging;

public record SuccessConfirmLineMessagingCommand(UserId UserId) : INotification;

internal sealed class SuccessConfirmLineMessagingHandler
    : INotificationHandler<SuccessConfirmLineMessagingCommand>
{
    private readonly OutlierDbContext dbContext;
    private readonly LineConfiguration lineConfiguration;


    public SuccessConfirmLineMessagingHandler(
        OutlierDbContext dbContext,
        IOptions<ClientConfiguration> clientConfiguration,
        IOptions<LineConfiguration> lineConfiguration,
        IPublisher publisher)
    {
        this.dbContext = dbContext;
        this.lineConfiguration = lineConfiguration.Value;
    }

    public async Task Handle(SuccessConfirmLineMessagingCommand command, CancellationToken cancellationToken)
    {

        var user =
            await dbContext.User.Where(u => u.Id == command.UserId)
                           .FirstAsync(cancellationToken);

        var fullName = $"{user!.FirstName} {user.LastName}";

        var topic = "ยืนยันสิทธิ์สำเร็จ\nSuccessfully confirmed rights";
        var nameLine = $"ชื่อ (Name) : {fullName}";
        var rewardLine = "รางวัลที่ได้รับ (Reward) : รางวัลถ่ายภาพคู่ กับเพิร์ธและแซนต้า (1-on-2 photo shoot with Pert and Santa)\n";

        var thaiBody = "ข้อความนี้จะเป็นหลักฐาน ในการยืนยันสิทธิ์ของท่าน รวมถึงเป็นการยืนยันตัวตน เพื่อเข้าร่วมงาน Omo Plus Scent Wonder ในวันที่ 13 กันยายน 2568\n";
        var engBody = "This message will serve as proof of your eligibility and as identity verification for participating in the Omo Plus Scent Wonder on 13 September 2025.\n";

        var thaiNote = "*กรุณานำบัตรประชาชนตัวจริง\nหรือเอกสารที่ราชการออกให้ที่มีชื่อและนามสกุลต้องตรงกับที่ลงทะเบียนในระบบเพื่อเป็นหลักฐานการยืนยันตัวตนเพื่อเข้าร่วมงาน\n";
        var engNote = "Please bring your original ID card or a government-issued document with your full name that matches the registration details in the system as proof of identity to attend the event.";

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
                Margin = Spacing.Xs,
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
                Text = nameLine,
                Size = ComponentSize.Sm,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Weight = Weight.Bold,
                Wrap = true,
            });
            container.Body.Contents.Add(new TextComponent()
            {
                Text = rewardLine,
                Size = ComponentSize.Sm,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Weight = Weight.Bold,
                Wrap = true,
            });

            // ข้อความไทย
            container.Body.Contents.Add(new TextComponent()
            {
                Text = thaiBody,
                Size = ComponentSize.Sm,
                Margin = Spacing.Md,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Weight = Weight.Bold,
                Wrap = true,
            });

            // ข้อความอังกฤษ
            container.Body.Contents.Add(new TextComponent()
            {
                Text = engBody,
                Size = ComponentSize.Sm,
                Margin = Spacing.Md,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Weight = Weight.Bold,
                Wrap = true,
            });

            // หมายเหตุไทย
            container.Body.Contents.Add(new TextComponent()
            {
                Text = thaiNote,
                Size = ComponentSize.Sm,
                Margin = Spacing.Md,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Weight = Weight.Regular,
                Wrap = true,
            });
            // หมายเหตุอังกฤษ
            container.Body.Contents.Add(new TextComponent()
            {
                Text = engNote,
                Size = ComponentSize.Sm,
                Margin = Spacing.Md,
                Color = this.lineConfiguration.Theme.SecondaryColor,
                Weight = Weight.Regular,
                Wrap = true,
            });

            var bubble = new FlexMessage(topic)
            {
                Contents = container,
            };


            var lineMessage = new LineMessage(
                user.Id,
                user.LineUserId,
                topic,
                $"{nameLine}\n{rewardLine}\n{thaiBody}\n{engBody}\n{thaiNote}\n{engNote}",
                JsonSerializer.Serialize(bubble));

            try
            {
                await lineMessagingClient.PushMessageAsync(user.LineUserId.Value, new FlexMessage[] { bubble });
                lineMessage.Success();
            }
            catch (Exception)
            {
                lineMessage.Fail();
            }
            finally
            {
                dbContext.LineMessage.Add(lineMessage);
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
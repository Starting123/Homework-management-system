using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;
using Outlier.Application.Common.Extensions.LineMessaging;
using Microsoft.AspNetCore.Http;
using Outlier.Application.Common.Extensions;

namespace Outlier.Application.Features.Receipt;

public partial class ReceiptController
{
    [HttpPost]
    public async ValueTask<IActionResult> CreateReceiptAsync(
       [FromForm] CreateReceiptRequest request,
       CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new CreateReceiptCommand(
                Entities.UserId.From(Guid.Parse(this.UserId!.Value)),
                request.Files,
                StoreId.From(request.StoreId)),
            cancellationToken);

        return result switch
        {
            CreateReceiptResult.Success success => this.Ok(success.Message),
            CreateReceiptResult.Notfound => this.NotFound(),
            CreateReceiptResult.Conflict conflict => this.Conflict(conflict.Message),
            _ => throw new NotSupportedException(),
        };
    }
}

public sealed record CreateReceiptRequest(
    IFormFileCollection Files,
    Guid StoreId);

public sealed class CreateReceiptRequestValidator : AbstractValidator<CreateReceiptRequest>
{
    public CreateReceiptRequestValidator()
    {
        this.RuleFor(r => r.Files)
            .NotEmpty()
            .NotNull();

        this.RuleFor(r => r.StoreId)
            .NotEmpty()
            .NotNull();
    }
}

public record CreateReceiptResult
{
    public sealed record Success(object? Message) : CreateReceiptResult;

    public sealed record Notfound(string? Message) : CreateReceiptResult;

    public sealed record Conflict(string Message) : CreateReceiptResult;
}

public sealed record CreateReceiptCommand(
    UserId UserId,
    IFormFileCollection Files,
    StoreId StoreId)
    : IRequest<CreateReceiptResult>;

internal class CreateReceiptHandle(
    OutlierDbContext dbContext,
    IPublisher publisher)
    : IRequestHandler<CreateReceiptCommand, CreateReceiptResult>
{
    public async Task<CreateReceiptResult> Handle(
        CreateReceiptCommand command,
        CancellationToken cancellationToken)
    {
        var storeExists = await dbContext.Store
            .AnyAsync(s => s.Id == command.StoreId, cancellationToken);

        if (!storeExists)
        {
            return new CreateReceiptResult.Notfound("ไม่พบร้านค้า");
        }

        var receipt = new Entities.Receipt(command.UserId, command.StoreId);

        dbContext.Receipt.Add(receipt);

        foreach (var file in command.Files)
        {
            var extenstion = Path.GetExtension(file.FileName);

            if (extenstion is null || extenstion.Trim().Equals(""))
            {
                extenstion = ".jpg";
            }

            var fileName = string.Format("{0}{1}", Guid.NewGuid(), extenstion);
            var imagePath = Path.Combine("receipt", fileName);
            FileExtension.Create(file, imagePath);

            var receiptImage = new ReceiptImage(receipt.Id, fileName, imagePath);

            dbContext.ReceiptImage.Add(receiptImage);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        await publisher.Publish(
            new ReceiptSubmitLineMessagingCommand(receipt.Id),
            cancellationToken);

        return new CreateReceiptResult.Success($"บันทึกรูปภาพสำเร็จ!");
    }
}
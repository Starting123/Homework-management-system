using MediatR;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Infrastructure;
using Outlier.Application.Entities;
using Microsoft.AspNetCore.Http;
using FluentValidation;
using Outlier.Application.Common.Constants;
using Outlier.Application.Common.Extensions;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Common.Extensions.LineMessaging;

namespace Outlier.Application.Features.Receipt;

public partial class ReceiptController
{
    [HttpPut("{receiptId:guid}")]
    public async ValueTask<IActionResult> UpdateReceiptAsync(
        Guid receiptId,
       [FromForm] UpdateReceiptRequest request,
       CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(
            new UpdateReceiptCommand(
                ReceiptId.From(receiptId),
                Entities.UserId.From(Guid.Parse(this.UserId!.Value)),
                request.Files,
                Entities.StoreId.From(request.StoreId),
                request.FileName),
            cancellationToken);

        return result switch
        {
            UpdateReceiptCommandResult.Success => Ok(),
            UpdateReceiptCommandResult.NotFound => NotFound(),
            _ => throw new NotSupportedException(),
        };
    }
}

public sealed record UpdateReceiptRequest(
    IFormFileCollection? Files,
    Guid StoreId,
    string[]? FileName);

public class UpdateReceiptRequestValidator : AbstractValidator<UpdateReceiptRequest>
{
    public UpdateReceiptRequestValidator()
    {
        RuleForEach(r => r.Files)
            .ChildRules(cr =>
            {
                cr.RuleFor(f => f!.ContentType)
                .Must(FileTypeConstant.IsImage)
                .WithMessage(FileTypeConstant.ImageFileErrorMessage);

                cr.RuleFor(f => f!.Length)
                .InclusiveBetween(ImageFileSizeConstant.MinImageFileSize, ImageFileSizeConstant.MaxImageFileSize)
                .WithMessage(ImageFileSizeConstant.ImageErrorMessage);
            });

        RuleFor(r => r.StoreId)
            .NotEmpty()
            .NotNull();
    }
}

public record UpdateReceiptCommandResult
{
    public sealed record Success() : UpdateReceiptCommandResult;

    public sealed record NotFound() : UpdateReceiptCommandResult;
}

public sealed record UpdateReceiptCommand(
    ReceiptId Id,
    UserId UserId,
    IFormFileCollection? Files,
    StoreId StoreId,
     string[]? FileName)
    : IRequest<UpdateReceiptCommandResult>;
internal sealed class UpdateReceiptCommandHandler(
    OutlierDbContext dbContext)
    : IRequestHandler<UpdateReceiptCommand, UpdateReceiptCommandResult>
{
    public async Task<UpdateReceiptCommandResult> Handle(
        UpdateReceiptCommand command,
        CancellationToken cancellationToken)
    {
        var receipt =
            await dbContext.Receipt
                          .Include(r => r.ReceiptImage)
                          .SingleOrDefaultAsync(r => r.Id == command.Id, cancellationToken);

        if (receipt is null)
        {
            return new UpdateReceiptCommandResult.NotFound();
        }

        var requestedFileNames = command.FileName ?? [];

        var existingImages = receipt.ReceiptImage.ToList();

        foreach (var fileName in requestedFileNames)
        {
            var existingImage = existingImages.FirstOrDefault(img => img.FileName == fileName);

            if (existingImage == null)
            {
                return new UpdateReceiptCommandResult.NotFound();
            }
        }

        var imagesToRemove = existingImages.Where(img => !requestedFileNames.Contains(img.FileName)).ToList();

        foreach (var imageToRemove in imagesToRemove)
        {
            string existingFilePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "files/receipt",
                imageToRemove.FileName);

            if (File.Exists(existingFilePath))
            {
                File.Delete(existingFilePath);
            }

            dbContext.ReceiptImage.Remove(imageToRemove);
        }

        if (command.Files is not null && command.Files.Count > 0)
        {
            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "receipt/");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            foreach (var file in command.Files)
            {
                var stream = file.OpenReadStream();

                string extension = Path.GetExtension(file.FileName);

                if (extension is null || extension.Trim().Equals(""))
                {
                    extension = ".jpg";
                }

                var fileName = string.Format("{0}{1}", Guid.NewGuid(), extension);

                var imagePath = Path.Combine("receipt", fileName);

                FileExtension.Create(file, imagePath);

                var receiptImage = new ReceiptImage(receipt.Id, fileName, imagePath);
                dbContext.ReceiptImage.Add(receiptImage);
            }
        }

        if (receipt.StoreId != command.StoreId)
        {
            var store = await dbContext.Store
                .FirstOrDefaultAsync(s => s.Id == command.StoreId, cancellationToken);

            if (store is null)
            {
                return new UpdateReceiptCommandResult.NotFound();
            }
        }
        receipt.UpdateByCustomer(command.StoreId);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new UpdateReceiptCommandResult.Success();
    }
}
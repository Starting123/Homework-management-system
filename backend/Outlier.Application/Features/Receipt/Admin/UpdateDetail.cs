using Outlier.Application.Infrastructure;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;
using Outlier.Application.Common.Enumerations;
using LanguageExt.Pipes;
using Outlier.Application.Common.Constants;
using Outlier.Application.Common.Extensions.LineMessaging;
using Outlier.Application.Entities.ValueObjects;

namespace Outlier.Application.Features.Receipt;

public partial class ReceiptManagementController
{
    [HttpPut("{receiptId:guid}")]
    public async ValueTask<IActionResult> UpdateDetailAsync(
        Guid receiptId,
        [FromForm] UpdateDetailRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await this.Mediator.Send(
            new UpdateDetailCommand(
                ReceiptId.From(receiptId),
                Entities.StoreId.From(request.StoreId),
                request.ReceiptNo,
                request.Status,
                request.Date,
                request.RemarkId.HasValue ? RemarkId.From(request.RemarkId ?? Guid.Empty) : null,
                request.OtherRemark,
                request.Products),
            cancellationToken);

        return result switch
        {
            UpdateDetailCommandResult.Success => this.Ok(),
            UpdateDetailCommandResult.NotFound => this.NotFound(),
            UpdateDetailCommandResult.Conflict conflict => this.Conflict(conflict.Message),
            UpdateDetailCommandResult.Failure failure => this.BadRequest(failure.Message),
            _ => throw new NotSupportedException(),
        };
    }
}

public record UpdateDetailProductRequest(
    Guid? Id,
    Guid ProductId,
    int Quantity,
    decimal UnitPrice,
    decimal Total,
    decimal? Discount,
    decimal NetTotal,
    Guid UOMId,
    string? Remark,
    ReceiptState State);

public record UpdateDetailRequest(
    Guid StoreId,
    string? ReceiptNo,
    ReceiptStatus Status,
    DateOnly Date,
    Guid? RemarkId,
    string? OtherRemark,
    List<UpdateDetailProductRequest>? Products);

public class UpdateDetailRequestValidator : AbstractValidator<UpdateDetailRequest>
{
    public UpdateDetailRequestValidator()
    {
        this.RuleFor(r => r.StoreId)
            .NotEmpty()
            .NotNull();

        this.RuleFor(r => r.ReceiptNo)
            .MaximumLength(30);

        this.RuleFor(r => r.Status)
            .IsInEnum()
            .NotNull();

        this.RuleFor(r => r.Date)
            .NotNull();

        this.RuleFor(r => r.Products)
            .ForEach(fe =>
            {
                fe.ChildRules(cr =>
                {
                    cr.RuleFor(r => r.ProductId)
                      .NotEmpty()
                      .NotNull();

                    cr.RuleFor(r => r.Quantity)
                      .NotNull();

                    cr.RuleFor(r => r.UnitPrice)
                      .NotNull();

                    cr.RuleFor(r => r.Total)
                      .NotNull();

                    cr.RuleFor(r => r.NetTotal)
                      .NotNull();
                });
            });
    }
}

public record UpdateDetailCommandResult
{
    public record Success() : UpdateDetailCommandResult;

    public record NotFound() : UpdateDetailCommandResult;

    public record Conflict(string Message) : UpdateDetailCommandResult;

    public record Failure(string Message) : UpdateDetailCommandResult;
}

public record UpdateDetailCommand(
    ReceiptId ReceiptId,
    StoreId StoreId,
    string? ReceiptNo,
    ReceiptStatus Status,
    DateOnly Date,
    RemarkId? RemarkId,
    string? OtherRemark,
    List<UpdateDetailProductRequest>? Products)
    : IRequest<UpdateDetailCommandResult>;

internal sealed class UpdateDetailCommandHandler(
    OutlierDbContext dbContext,
    IPublisher publisher)
    : IRequestHandler<UpdateDetailCommand, UpdateDetailCommandResult>
{
    public async Task<UpdateDetailCommandResult> Handle(
            UpdateDetailCommand command,
            CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(command.ReceiptNo) && command.ReceiptNo != ReceiptNoConstant.DuplicateReceiptNo &&
        await dbContext.Receipt.AnyAsync(r => r.Id != command.ReceiptId && r.ReceiptNo == command.ReceiptNo, cancellationToken))
        {
            return new UpdateDetailCommandResult.Conflict("เลขที่ใบเสร็จซ้ำ");
        }

        var receipt =
            await dbContext.Receipt
                                .Include(r => r.User)
                                .Include(r => r.ReceiptImage)
                                .Include(r => r.Remark)
                                .Include(r => r.ReceiptProduct)
                                    .ThenInclude(p => p.Product)
                                .Include(r => r.Store)
                           .SingleOrDefaultAsync(
                                r => r.Id == command.ReceiptId,
                                cancellationToken);

        if (receipt is null)
        {
            return new UpdateDetailCommandResult.NotFound();
        }

        if (receipt.Status != ReceiptStatus.Active)
        {
            return new UpdateDetailCommandResult.Failure("ไม่สามารถบันทึกข้อมูลที่อนุมัติหรือปฏิเสธแล้วได้");
        }

        if (command.Status == ReceiptStatus.Reject || command.Status == ReceiptStatus.Active)
        {
            receipt.UpdateByAdmin(
                command.StoreId,
                command.ReceiptNo,
                command.Status,
                command.Date,
                command.RemarkId,
                command.OtherRemark,
                command.Products?.Sum(p => p.Total) ?? 0,
                command.Products?.Sum(p => p.Discount) ?? 0,
                command.Products?.Sum(p => p.NetTotal) ?? 0,
                null);

            dbContext.Receipt.Update(receipt);

            await dbContext.SaveChangesAsync(cancellationToken);

            if (command.Status == ReceiptStatus.Reject)
            {
                await publisher.Publish(
                    new RejectReceiptLineMessagingCommand(command.ReceiptId),
                    cancellationToken);
            }

            return new UpdateDetailCommandResult.Success();
        }

        var Points = 0;

        if (command.Products is not null && command.Products.Any())
        {
            var add = command.Products.Where(p => p.State == ReceiptState.Add);

            if (add is not null && add.Any())
            {
                decimal totalEligibleAmount = 0;
                bool hasSpecialProduct = false;

                foreach (var product in add)
                {
                    var receipProduct = new ReceiptProduct(
                        command.ReceiptId,
                        ProductId.From(product.ProductId),
                        product.Quantity,
                        product.UnitPrice,
                        product.Total,
                        product.Discount,
                        product.NetTotal,
                        UOMId.From(product.UOMId),
                        product.Remark);

                    dbContext.ReceiptProduct.Add(receipProduct);

                    var productEntity =
                        await dbContext.Product
                                       .SingleOrDefaultAsync(p => p.Id == receipProduct.ProductId, cancellationToken);

                    if (productEntity is null)
                    {
                        return new UpdateDetailCommandResult.Failure($"ไม่พบสินค้า {receipProduct.ProductId}");
                    }

                    if (productEntity!.IsLiquidFormula || productEntity.IsSpecial)
                    {
                        totalEligibleAmount += product.NetTotal;

                        if (productEntity!.IsSpecial)
                        {
                            hasSpecialProduct = true;
                        }
                    }
                }

                Points = (int)Math.Floor(totalEligibleAmount / 199);
                if (hasSpecialProduct)
                {
                    Points *= 2;
                }
            }
        }

        receipt.UpdateByAdmin(
            command.StoreId,
            command.ReceiptNo,
            command.Status,
            command.Date,
            command.RemarkId,
            command.OtherRemark,
            command.Products?.Sum(p => p.Total) ?? 0,
            command.Products?.Sum(p => p.Discount) ?? 0,
            command.Products?.Sum(p => p.NetTotal) ?? 0,
            Points);

        receipt.User.UpdatePoint(Points);

        dbContext.Receipt.Update(receipt);

        await dbContext.SaveChangesAsync(cancellationToken);

        await publisher.Publish(new ApproveReceiptLineMessagingCommand(command.ReceiptId), cancellationToken);

        return new UpdateDetailCommandResult.Success();
    }
}
using Vogen;

namespace Outlier.Application.Entities;

[ValueObject(typeof(Guid), Conversions.EfCoreValueConverter)]
public partial struct ReceiptProductId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("ReceiptProductId cannot be an empty GUID.");
}

public class ReceiptProduct : AuditInfoEntity<ReceiptProductId>
{
    public override ReceiptProductId Id { get; protected init; }

    public ReceiptId ReceiptId { get; private init; }

    public ProductId ProductId { get; private set; }

    public int Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    public decimal Total { get; private set; }

    public decimal? Discount { get; private set; }

    public decimal NetTotal { get; private set; }

    public UOMId UOMId { get; private set; }

    public string? Remark { get; private set; }

    public virtual Receipt Receipt { get; }

    public virtual Product Product { get; }

    public virtual UOM UOM { get; }

    public ReceiptProduct(
        ReceiptId receiptId,
        ProductId productId,
        int quantity,
        decimal unitPrice,
        decimal total,
        decimal? discount,
        decimal netTotal,
        UOMId UOMId,
        string? remark)
    {
        Id = ReceiptProductId.From(Guid.NewGuid());
        this.ReceiptId = receiptId;
        this.ProductId = productId;
        this.Quantity = quantity;
        this.UnitPrice = unitPrice;
        this.Total = total;
        this.Discount = discount;
        this.NetTotal = netTotal;
        this.UOMId = UOMId;
        this.Remark = remark;
    }

    public void Update(
        ProductId productId,
        int quantity,
        decimal unitPrice,
        decimal total,
        decimal? discount,
        decimal netTotal,
        UOMId UOMId,
        string? remark)
    {
        this.ProductId = productId;
        this.Quantity = quantity;
        this.UnitPrice = unitPrice;
        this.Total = total;
        this.Discount = discount;
        this.NetTotal = netTotal;
        this.UOMId = UOMId;
        this.Remark = remark;
    }
}
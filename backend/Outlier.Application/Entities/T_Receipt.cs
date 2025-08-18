using Vogen;

namespace Outlier.Application.Entities;

[ValueObject(typeof(Guid), Conversions.EfCoreValueConverter)]
public partial struct ReceiptId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("ReceiptId cannot be an empty GUID.");
}

public enum ReceiptStatus
{
    Active,
    Approve,
    Reject,
}

public class Receipt : AuditInfoEntity<ReceiptId>
{
    public override ReceiptId Id { get; protected init; }

    public UserId UserId { get; private init; }

    public string? ReceiptNo { get; private set; }

    public StoreId StoreId { get; private set; }

    public ReceiptStatus Status { get; private set; }

    public DateOnly? Date { get; private set; }

    public RemarkId? RemarkId { get; private set; }

    public string? OtherRemark { get; private set; }

    public int? Points { get; private set; }

    public decimal Total { get; private set; }

    public decimal? Discount { get; private set; }

    public decimal NetTotal { get; private set; }

    public virtual User User { get; }

    public virtual Store Store { get; }

    public virtual Remark Remark { get; }

    public virtual ICollection<ReceiptImage> ReceiptImage { get; }

    public virtual ICollection<ReceiptProduct> ReceiptProduct { get; }

    public Receipt(
        UserId userId,
        StoreId storeId
    )
    {
        this.Id = ReceiptId.From(Guid.NewGuid());
        this.UserId = userId;
        this.StoreId = storeId;
        this.Status = ReceiptStatus.Active;
    }

    public void UpdateByCustomer(StoreId storeId)
    {
        this.StoreId = storeId;
        this.Status = ReceiptStatus.Active;
        this.RemarkId = null;
        this.OtherRemark = null;
    }

    public void UpdateByAdmin(
        StoreId storeId,
        string? receiptNo,
        ReceiptStatus status,
        DateOnly date,
        RemarkId? remarkId,
        string? OtherRemark,
        decimal total,
        decimal? discount,
        decimal netTotal,
        int? points)
    {
        this.StoreId = storeId;
        this.ReceiptNo = receiptNo;
        this.Status = status;
        this.Date = date;
        this.RemarkId = remarkId;
        this.OtherRemark = OtherRemark;
        this.Total = total;
        this.Discount = discount;
        this.NetTotal = netTotal;
        this.Points = points;
    }

    public void UpdatePoint(int points)
    {
        this.Points = points;
    }
}
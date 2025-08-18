using Vogen;

namespace Outlier.Application.Entities;

[ValueObject(typeof(Guid), Conversions.EfCoreValueConverter)]
public partial struct ReceiptImageId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("ReceiptImageId cannot be an empty GUID.");
}

public class ReceiptImage : AuditInfoEntity<ReceiptImageId>
{
    public override ReceiptImageId Id { get; protected init; }

    public ReceiptId ReceiptId { get; private init; }

    public string FileName { get; private set; }

    public string ImagePath { get; private set; }

    public virtual Receipt Receipt { get; }

    public ReceiptImage(
        ReceiptId receiptId,
        string fileName,
        string imagePath
    )
    {
        this.Id = ReceiptImageId.From(Guid.NewGuid());
        this.ReceiptId = receiptId;
        this.FileName = fileName;
        this.ImagePath = imagePath;
    }
}
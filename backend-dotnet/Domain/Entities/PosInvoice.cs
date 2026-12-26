namespace PosBridge.Api.Domain.Entities;

public sealed record PosInvoiceLine(
    int ProductId,
    string Sku,
    decimal Quantity,
    decimal UnitPrice
)
{
    public decimal LineTotal => Math.Round(Quantity * UnitPrice, 2, MidpointRounding.AwayFromZero);
}

public sealed class PosInvoice
{
    public string IdempotencyKey { get; }
    public int StoreId { get; }
    public string InvoiceNo { get; }
    public DateTimeOffset CreatedAtUtc { get; }
    public IReadOnlyList<PosInvoiceLine> Lines { get; }
    public decimal PaidAmount { get; }
    public decimal GrandTotal => Lines.Sum(line => line.LineTotal);
    public decimal DueAmount => Math.Max(0m, GrandTotal - PaidAmount);

    public PosInvoice(
        string idempotencyKey,
        int storeId,
        string invoiceNo,
        DateTimeOffset createdAtUtc,
        IReadOnlyList<PosInvoiceLine> lines,
        decimal paidAmount)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            throw new ArgumentException("IdempotencyKey is required.", nameof(idempotencyKey));
        if (storeId <= 0)
            throw new ArgumentOutOfRangeException(nameof(storeId), "StoreId must be positive.");
        if (lines.Count == 0)
            throw new ArgumentException("Invoice must contain at least one line item.", nameof(lines));
        if (paidAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(paidAmount), "PaidAmount cannot be negative.");

        IdempotencyKey = idempotencyKey.Trim();
        StoreId = storeId;
        InvoiceNo = invoiceNo.Trim();
        CreatedAtUtc = createdAtUtc;
        Lines = lines;
        PaidAmount = paidAmount;
    }
}

using System.Collections.Concurrent;
using PosBridge.Api.Domain.Entities;

namespace PosBridge.Api.Application.Services;

public sealed record SyncResult(
    string InvoiceNo,
    bool WasDuplicate,
    decimal GrandTotal,
    decimal DueAmount,
    DateTimeOffset SyncedAtUtc
);

public sealed class InvoiceSyncService
{
    private readonly ConcurrentDictionary<string, SyncResult> _processed = new(StringComparer.Ordinal);

    public SyncResult SyncOfflineInvoice(PosInvoice invoice)
    {
        var tenantKey = $"{invoice.StoreId}:{invoice.IdempotencyKey}";

        if (_processed.TryGetValue(tenantKey, out var existing))
        {
            return existing with { WasDuplicate = true };
        }

        var result = new SyncResult(
            InvoiceNo: invoice.InvoiceNo,
            WasDuplicate: false,
            GrandTotal: invoice.GrandTotal,
            DueAmount: invoice.DueAmount,
            SyncedAtUtc: DateTimeOffset.UtcNow
        );

        return _processed.GetOrAdd(tenantKey, result);
    }
}

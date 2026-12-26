using PosBridge.Api.Application.Services;
using PosBridge.Api.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<InvoiceSyncService>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
{
    service = "PosBridge.Api",
    status = "healthy",
    timestampUtc = DateTimeOffset.UtcNow
}));

app.MapPost("/api/v1/pos/sync", (SyncInvoiceRequest request, InvoiceSyncService syncService) =>
{
    try
    {
        var invoice = new PosInvoice(
            idempotencyKey: request.IdempotencyKey,
            storeId: request.StoreId,
            invoiceNo: request.InvoiceNo,
            createdAtUtc: request.CreatedAtUtc,
            lines: request.Lines,
            paidAmount: request.PaidAmount
        );

        var result = syncService.SyncOfflineInvoice(invoice);
        return result.WasDuplicate
            ? Results.Ok(result)
            : Results.Created($"/api/v1/pos/invoices/{result.InvoiceNo}", result);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.Run();

public sealed record SyncInvoiceRequest(
    string IdempotencyKey,
    int StoreId,
    string InvoiceNo,
    DateTimeOffset CreatedAtUtc,
    IReadOnlyList<PosInvoiceLine> Lines,
    decimal PaidAmount
);

namespace InventoryKPI.Models;

public record SalesInvoice(
    string InvoiceId,
    string ProductId,
    int Quantity,
    decimal UnitPrice,
    DateTime InvoiceDate
);
namespace InventoryKPI.Models;

public record PurchaseOrder(
    string OrderId,
    string ProductId,
    int Quantity,
    decimal UnitCost,
    DateTime PurchaseDate
);
namespace InventoryKPI.Models;

public class ProductKpiState
{
    public string ProductId { get; }

    public int TotalPurchased { get; private set; }
    public int TotalSold { get; private set; }

    public decimal TotalPurchaseCost { get; private set; }

    public Queue<(DateTime PurchaseDate, int Quantity)> UnsoldBatches { get; }

    public ProductKpiState(string productId)
    {
        ProductId = productId;
        UnsoldBatches = new Queue<(DateTime, int)>();
    }

    public int CurrentStock => TotalPurchased - TotalSold;
    public bool IsOutOfStock => CurrentStock <= 0;

    public void AddPurchase(int quantity, decimal unitCost, DateTime purchaseDate)
    {
        TotalPurchased += quantity;
        TotalPurchaseCost += quantity * unitCost;
        UnsoldBatches.Enqueue((purchaseDate, quantity));
    }

    public void AddSale(int quantity)
    {
        TotalSold += quantity;

        while (quantity > 0 && UnsoldBatches.Count > 0)
        {
            var batch = UnsoldBatches.Dequeue();

            if (batch.Quantity > quantity)
            {
                UnsoldBatches.Enqueue((batch.PurchaseDate, batch.Quantity - quantity));
                quantity = 0;
            }
            else
            {
                quantity -= batch.Quantity;
            }
        }
    }
}
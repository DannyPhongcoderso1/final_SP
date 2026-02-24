using System.Collections.Concurrent;
using System.Linq;
using InventoryKPI.Models;

namespace InventoryKPI.Services;

public class InventoryService
{
    private readonly ConcurrentDictionary<string, ProductKpiState> _inventoryState = new();
    public void ProcessProductUpdate(string productId, int qty, decimal unitCost, DateTime date, bool isPurchase)
    {
        var product = GetOrAddProduct(productId);

        if (isPurchase)
            product.AddPurchase(qty, unitCost, date);
        else
            product.AddSale(qty);

        if (product.IsOutOfStock)
        {
            Logger.Log($"[CẢNH BÁO] {productId} đã hết hàng!");
        }
    }

    public int GetTotalSkus()
    {
        return _inventoryState.Count;
    }
    

    public int GetOutOfStockSkus()
    {
        return _inventoryState.Values.Count(p => p.CurrentStock <= 0);
    }

    // add sản phẩm mới
    public ProductKpiState GetOrAddProduct(string productId)
    {
        return _inventoryState.GetOrAdd(productId, id => new ProductKpiState(id));
    }
}

public static class Logger
{
    public static void Log(string message)
    {
        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}");
    }
}

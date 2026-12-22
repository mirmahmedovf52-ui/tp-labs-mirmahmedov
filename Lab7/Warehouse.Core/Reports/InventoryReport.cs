
using Warehouse.Core.Models;

namespace Warehouse.Core.Reports;

public class InventoryReport
{
    public IReadOnlyList<Product> Products { get; }
    public decimal TotalStockValue { get; }
    public int TotalProductTypes { get; }
    public int TotalQuantity { get; }

    public InventoryReport(IReadOnlyList<Product> products)
    {
        Products = products;
        TotalStockValue = products.Sum(p => p.Price * p.Quantity);
        TotalProductTypes = products.Count;
        TotalQuantity = products.Sum(p => p.Quantity);
    }
}

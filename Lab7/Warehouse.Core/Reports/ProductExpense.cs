
namespace Warehouse.Core.Reports;

public class ProductExpense
{
    public int ProductId { get; }
    public string ProductName { get; }
    public int TotalQuantity { get; }

    public ProductExpense(int productId, string productName, int totalQuantity)
    {
        ProductId = productId;
        ProductName = productName;
        TotalQuantity = totalQuantity;
    }
}

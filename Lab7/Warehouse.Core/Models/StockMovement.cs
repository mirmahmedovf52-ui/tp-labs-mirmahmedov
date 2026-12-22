
namespace Warehouse.Core.Models;

public enum MovementType
{
    Income,
    Expense
}

public class StockMovement
{
    public int Id { get; }
    public int ProductId { get; }
    public MovementType Type { get; }
    public int Quantity { get; }
    public DateTime Date { get; }

    public StockMovement(
        int id,
        int productId,
        MovementType type,
        int quantity,
        DateTime date)
    {
        if (id <= 0)
            throw new ArgumentException("ID операции должен быть положительным.");

        if (productId <= 0)
            throw new ArgumentException("ID товара должен быть положительным.");

        if (quantity <= 0)
            throw new ArgumentException("Количество должно быть положительным.");

        Id = id;
        ProductId = productId;
        Type = type;
        Quantity = quantity;
        Date = date;
    }
}

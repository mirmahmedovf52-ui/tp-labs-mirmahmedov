
namespace Warehouse.Core.Models;

public class Product
{
    public int Id { get; }
    public string Name { get; }
    public decimal Price { get; }
    public int Quantity { get; private set; }

    public Product(int id, string name, decimal price, int quantity = 0)
    {
        if (id <= 0)
            throw new ArgumentException("ID должен быть положительным.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название товара не может быть пустым.");

        if (price < 0)
            throw new ArgumentException("Цена не может быть отрицательной.");

        if (quantity < 0)
            throw new ArgumentException("Количество не может быть отрицательным.");

        Id = id;
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public void AddStock(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Количество должно быть положительным.");

        Quantity += amount;
    }

    public void RemoveStock(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Количество должно быть положительным.");

        if (amount > Quantity)
            throw new InvalidOperationException("Недостаточно товара на складе.");

        Quantity -= amount;
    }
}

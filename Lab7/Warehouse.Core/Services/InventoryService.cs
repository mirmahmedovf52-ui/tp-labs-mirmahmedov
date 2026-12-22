
using Warehouse.Core.Interfaces;
using Warehouse.Core.Models;
using Warehouse.Core.Reports;

namespace Warehouse.Core.Services;

public class InventoryService
{
    private readonly IInventoryStorage _storage;
    private readonly List<Product> _products;
    private readonly List<StockMovement> _movements;

    public IReadOnlyList<Product> Products => _products.AsReadOnly();

    public IReadOnlyList<StockMovement> Movements => _movements.AsReadOnly();

    public InventoryService(IInventoryStorage storage)
    {
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));

        _products = _storage.LoadProducts();
        _movements = _storage.LoadMovements();
    }

    public void AddProduct(Product product)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        if (_products.Any(p => p.Id == product.Id))
            throw new InvalidOperationException("Товар с таким ID уже существует.");

        if (_products.Any(p => string.Equals(
            p.Name, product.Name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Товар с таким названием уже существует.");

        _products.Add(product);
        SaveData();
    }

    public Product? GetProductById(int id)
    {
        return _products.FirstOrDefault(p => p.Id == id);
    }

    public void ReceiveProduct(int productId, int quantity)
    {
        Product product = GetRequiredProduct(productId);

        product.AddStock(quantity);

        AddMovement(productId, MovementType.Income, quantity);
        SaveData();
    }

    public void ShipProduct(int productId, int quantity)
    {
        Product product = GetRequiredProduct(productId);

        product.RemoveStock(quantity);

        AddMovement(productId, MovementType.Expense, quantity);
        SaveData();
    }

    public decimal GetTotalStockValue()
    {
        return _products.Sum(p => p.Price * p.Quantity);
    }

    public InventoryReport GetInventoryReport()
    {
        return new InventoryReport(_products);
    }

    public IReadOnlyList<Product> GetProductsByQuantity()
    {
        return _products
            .OrderByDescending(p => p.Quantity)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<ProductExpense> GetTopProductsByExpense(int count)
    {
        if (count <= 0)
            throw new ArgumentException("Количество позиций должно быть положительным.");

        return _movements
            .Where(m => m.Type == MovementType.Expense)
            .GroupBy(m => m.ProductId)
            .Select(g =>
            {
                Product? product = GetProductById(g.Key);

                return product == null
                    ? null
                    : new ProductExpense(
                        product.Id,
                        product.Name,
                        g.Sum(m => m.Quantity));
            })
            .Where(p => p != null)
            .OrderByDescending(p => p!.TotalQuantity)
            .Take(count)
            .Select(p => p!)
            .ToList()
            .AsReadOnly();
    }

    private Product GetRequiredProduct(int productId)
    {
        return GetProductById(productId)
            ?? throw new InvalidOperationException("Товар не найден.");
    }

    private void AddMovement(int productId, MovementType type, int quantity)
    {
        int movementId = _movements.Count == 0
            ? 1
            : _movements.Max(m => m.Id) + 1;

        _movements.Add(new StockMovement(
            movementId,
            productId,
            type,
            quantity,
            DateTime.Now));
    }

    private void SaveData()
    {
        _storage.SaveProducts(_products);
        _storage.SaveMovements(_movements);
    }
}

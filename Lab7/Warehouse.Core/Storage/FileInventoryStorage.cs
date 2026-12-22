
using System.Text.Json;
using Warehouse.Core.Interfaces;
using Warehouse.Core.Models;

namespace Warehouse.Core.Storage;

public class FileInventoryStorage : IInventoryStorage
{
    private readonly string _productsFile;
    private readonly string _movementsFile;

    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public FileInventoryStorage(string directory)
    {
        if (string.IsNullOrWhiteSpace(directory))
            throw new ArgumentException("Путь к папке не может быть пустым.");

        Directory.CreateDirectory(directory);

        _productsFile = Path.Combine(directory, "products.json");
        _movementsFile = Path.Combine(directory, "movements.json");
    }

    public List<Product> LoadProducts()
    {
        if (!File.Exists(_productsFile))
            return [];

        string json = File.ReadAllText(_productsFile);

        return JsonSerializer.Deserialize<List<Product>>(json, _options) ?? [];
    }

    public List<StockMovement> LoadMovements()
    {
        if (!File.Exists(_movementsFile))
            return [];

        string json = File.ReadAllText(_movementsFile);

        return JsonSerializer.Deserialize<List<StockMovement>>(json, _options) ?? [];
    }

    public void SaveProducts(List<Product> products)
    {
        string json = JsonSerializer.Serialize(products, _options);

        File.WriteAllText(_productsFile, json);
    }

    public void SaveMovements(List<StockMovement> movements)
    {
        string json = JsonSerializer.Serialize(movements, _options);

        File.WriteAllText(_movementsFile, json);
    }
}

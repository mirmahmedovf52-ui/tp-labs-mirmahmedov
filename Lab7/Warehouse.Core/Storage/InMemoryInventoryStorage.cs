
using Warehouse.Core.Interfaces;
using Warehouse.Core.Models;

namespace Warehouse.Core.Storage;

public class InMemoryInventoryStorage : IInventoryStorage
{
    private List<Product> _products = [];
    private List<StockMovement> _movements = [];

    public List<Product> LoadProducts()
    {
        return _products.ToList();
    }

    public List<StockMovement> LoadMovements()
    {
        return _movements.ToList();
    }

    public void SaveProducts(List<Product> products)
    {
        _products = products.ToList();
    }

    public void SaveMovements(List<StockMovement> movements)
    {
        _movements = movements.ToList();
    }
}


using Warehouse.Core.Models;

namespace Warehouse.Core.Interfaces;

public interface IInventoryStorage
{
    List<Product> LoadProducts();

    List<StockMovement> LoadMovements();

    void SaveProducts(List<Product> products);

    void SaveMovements(List<StockMovement> movements);
}

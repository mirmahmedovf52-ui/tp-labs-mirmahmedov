
using Warehouse.Core.Models;
using Warehouse.Core.Services;
using Warehouse.Core.Storage;
using Xunit;

namespace Warehouse.Tests;

public class InventoryServiceTests
{
    [Fact]
    public void AddProduct_AddsProductToInventory()
    {
        InventoryService service = new(new InMemoryInventoryStorage());
        Product product = new(1, "Ноутбук", 50000);

        service.AddProduct(product);

        Assert.Single(service.Products);
        Assert.Equal("Ноутбук", service.Products[0].Name);
    }

    [Fact]
    public void AddProduct_ThrowsException_WhenIdAlreadyExists()
    {
        InventoryService service = new(new InMemoryInventoryStorage());

        service.AddProduct(new Product(1, "Ноутбук", 50000));

        Assert.Throws<InvalidOperationException>(
            () => service.AddProduct(new Product(1, "Монитор", 20000)));
    }

    [Fact]
    public void AddProduct_ThrowsException_WhenNameAlreadyExists()
    {
        InventoryService service = new(new InMemoryInventoryStorage());

        service.AddProduct(new Product(1, "Ноутбук", 50000));

        Assert.Throws<InvalidOperationException>(
            () => service.AddProduct(new Product(2, "ноутбук", 60000)));
    }

    [Fact]
    public void ReceiveProduct_IncreasesProductQuantity()
    {
        InventoryService service = new(new InMemoryInventoryStorage());

        service.AddProduct(new Product(1, "Мышь", 1000));
        service.ReceiveProduct(1, 10);

        Assert.Equal(10, service.GetProductById(1)!.Quantity);
    }

    [Fact]
    public void ShipProduct_DecreasesProductQuantity()
    {
        InventoryService service = new(new InMemoryInventoryStorage());

        service.AddProduct(new Product(1, "Клавиатура", 2000, 10));
        service.ShipProduct(1, 4);

        Assert.Equal(6, service.GetProductById(1)!.Quantity);
    }

    [Fact]
    public void ShipProduct_ThrowsException_WhenNotEnoughStock()
    {
        InventoryService service = new(new InMemoryInventoryStorage());

        service.AddProduct(new Product(1, "Монитор", 20000, 2));

        Assert.Throws<InvalidOperationException>(
            () => service.ShipProduct(1, 5));
    }

    [Fact]
    public void GetTotalStockValue_ReturnsCorrectValue()
    {
        InventoryService service = new(new InMemoryInventoryStorage());

        service.AddProduct(new Product(1, "Ноутбук", 50000, 2));
        service.AddProduct(new Product(2, "Мышь", 1000, 5));

        decimal result = service.GetTotalStockValue();

        Assert.Equal(105000, result);
    }

    [Fact]
    public void GetTopProductsByExpense_ReturnsProductsInDescendingOrder()
    {
        InventoryService service = new(new InMemoryInventoryStorage());

        service.AddProduct(new Product(1, "Ноутбук", 50000, 20));
        service.AddProduct(new Product(2, "Мышь", 1000, 20));

        service.ShipProduct(1, 3);
        service.ShipProduct(2, 7);

        var result = service.GetTopProductsByExpense(2);

        Assert.Equal(2, result.Count);
        Assert.Equal("Мышь", result[0].ProductName);
        Assert.Equal(7, result[0].TotalQuantity);
        Assert.Equal("Ноутбук", result[1].ProductName);
        Assert.Equal(3, result[1].TotalQuantity);
    }
}

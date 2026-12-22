
using Warehouse.Core.Models;

namespace Warehouse.Tests;

public class ProductTests
{
    [Fact]
    public void Constructor_CreatesProduct()
    {
        Product product = new(1, "Ноутбук", 50000, 10);

        Assert.Equal(1, product.Id);
        Assert.Equal("Ноутбук", product.Name);
        Assert.Equal(50000, product.Price);
        Assert.Equal(10, product.Quantity);
    }

    [Fact]
    public void Constructor_ThrowsException_WhenNameIsEmpty()
    {
        Assert.Throws<ArgumentException>(
            () => new Product(1, "", 100, 5));
    }

    [Fact]
    public void Constructor_ThrowsException_WhenPriceIsNegative()
    {
        Assert.Throws<ArgumentException>(
            () => new Product(1, "Монитор", -100, 5));
    }

    [Fact]
    public void AddStock_IncreasesQuantity()
    {
        Product product = new(1, "Клавиатура", 2000, 5);

        product.AddStock(3);

        Assert.Equal(8, product.Quantity);
    }

    [Fact]
    public void AddStock_ThrowsException_WhenAmountIsZero()
    {
        Product product = new(1, "Мышь", 1000, 5);

        Assert.Throws<ArgumentException>(
            () => product.AddStock(0));
    }

    [Fact]
    public void RemoveStock_DecreasesQuantity()
    {
        Product product = new(1, "Принтер", 15000, 10);

        product.RemoveStock(4);

        Assert.Equal(6, product.Quantity);
    }

    [Fact]
    public void RemoveStock_ThrowsException_WhenNotEnoughStock()
    {
        Product product = new(1, "Телефон", 30000, 2);

        Assert.Throws<InvalidOperationException>(
            () => product.RemoveStock(5));
    }

    [Fact]
    public void RemoveStock_ThrowsException_WhenAmountIsZero()
    {
        Product product = new(1, "Планшет", 25000, 5);

        Assert.Throws<ArgumentException>(
            () => product.RemoveStock(0));
    }
}

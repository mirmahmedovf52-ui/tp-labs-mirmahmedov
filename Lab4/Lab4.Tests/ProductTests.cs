
using System;
using Lab4.Core.Models;
using Xunit;

namespace Lab4.Tests;

public class ProductTests
{
    [Fact]
    public void Electronics_GetDiscountedPrice_ReturnsFivePercentDiscount()
    {
        Electronics product = new Electronics("Телефон", 10000m, "Samsung", 12);

        decimal result = product.GetDiscountedPrice();

        Assert.Equal(9500m, result);
    }

    [Fact]
    public void Electronics_EmptyBrand_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => new Electronics("Телефон", 10000m, "", 12));
    }

    [Fact]
    public void Electronics_NegativeWarranty_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Electronics("Телефон", 10000m, "Samsung", -1));
    }

    [Fact]
    public void GroceryProduct_CloseExpirationDate_ReturnsTwentyPercentDiscount()
    {
        GroceryProduct product = new GroceryProduct(
            "Молоко", 100m, DateTime.Today.AddDays(2));

        decimal result = product.GetDiscountedPrice();

        Assert.Equal(80m, result);
    }

    [Fact]
    public void GroceryProduct_FarExpirationDate_ReturnsFullPrice()
    {
        GroceryProduct product = new GroceryProduct(
            "Чай", 100m, DateTime.Today.AddDays(10));

        decimal result = product.GetDiscountedPrice();

        Assert.Equal(100m, result);
    }

    [Fact]
    public void GroceryProduct_PastExpirationDate_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new GroceryProduct("Молоко", 100m, DateTime.Today.AddDays(-1)));
    }

    [Fact]
    public void Clothing_GetDiscountedPrice_ReturnsTenPercentDiscount()
    {
        Clothing product = new Clothing("Футболка", 1000m, "M", "Хлопок");

        decimal result = product.GetDiscountedPrice();

        Assert.Equal(900m, result);
    }

    [Fact]
    public void Clothing_EmptySize_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => new Clothing("Футболка", 1000m, "", "Хлопок"));
    }

    [Fact]
    public void Product_NegativePrice_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Electronics("Телефон", -100m, "Samsung", 12));
    }
}

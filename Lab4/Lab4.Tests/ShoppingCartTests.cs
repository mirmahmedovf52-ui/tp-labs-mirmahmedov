
using System;
using Lab4.Core.Models;
using Xunit;

namespace Lab4.Tests;

public class ShoppingCartTests
{
    [Fact]
    public void AddProduct_ValidProduct_AddsToCart()
    {
        ShoppingCart cart = new ShoppingCart();
        Electronics product = new Electronics("Телефон", 10000m, "Samsung", 12);

        cart.AddProduct(product);

        Assert.Single(cart.Products);
        Assert.False(cart.IsEmpty());
    }

    [Fact]
    public void AddProduct_NullProduct_ThrowsException()
    {
        ShoppingCart cart = new ShoppingCart();

        Assert.Throws<ArgumentNullException>(
            () => cart.AddProduct(null!));
    }

    [Fact]
    public void RemoveProduct_ExistingProduct_RemovesFromCart()
    {
        ShoppingCart cart = new ShoppingCart();
        Electronics product = new Electronics("Телефон", 10000m, "Samsung", 12);
        cart.AddProduct(product);

        bool result = cart.RemoveProduct("телефон");

        Assert.True(result);
        Assert.Empty(cart.Products);
    }

    [Fact]
    public void RemoveProduct_MissingProduct_ReturnsFalse()
    {
        ShoppingCart cart = new ShoppingCart();

        bool result = cart.RemoveProduct("Телефон");

        Assert.False(result);
    }

    [Fact]
    public void RemoveProduct_EmptyName_ThrowsException()
    {
        ShoppingCart cart = new ShoppingCart();

        Assert.Throws<ArgumentException>(
            () => cart.RemoveProduct(""));
    }

    [Fact]
    public void GetTotal_ReturnsDiscountedTotal()
    {
        ShoppingCart cart = new ShoppingCart();
        cart.AddProduct(new Electronics("Телефон", 10000m, "Samsung", 12));
        cart.AddProduct(new Clothing("Футболка", 1000m, "M", "Хлопок"));

        decimal result = cart.GetTotal();

        Assert.Equal(10400m, result);
    }

    [Fact]
    public void GetOriginalTotal_ReturnsFullPrice()
    {
        ShoppingCart cart = new ShoppingCart();
        cart.AddProduct(new Electronics("Телефон", 10000m, "Samsung", 12));
        cart.AddProduct(new Clothing("Футболка", 1000m, "M", "Хлопок"));

        decimal result = cart.GetOriginalTotal();

        Assert.Equal(11000m, result);
    }

    [Fact]
    public void GetTotalDiscount_ReturnsDiscountAmount()
    {
        ShoppingCart cart = new ShoppingCart();
        cart.AddProduct(new Electronics("Телефон", 10000m, "Samsung", 12));
        cart.AddProduct(new Clothing("Футболка", 1000m, "M", "Хлопок"));

        decimal result = cart.GetTotalDiscount();

        Assert.Equal(600m, result);
    }

    [Fact]
    public void Clear_RemovesAllProducts()
    {
        ShoppingCart cart = new ShoppingCart();
        cart.AddProduct(new Electronics("Телефон", 10000m, "Samsung", 12));

        cart.Clear();

        Assert.True(cart.IsEmpty());
        Assert.Empty(cart.Products);
    }
}

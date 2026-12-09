
using System;
using Lab4.Core;
using Xunit;

namespace Lab4.Tests;

public class MathAlgorithmsTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(5, 120)]
    [InlineData(10, 3628800)]
    public void Factorial_ValidNumber_ReturnsResult(int n, long expected)
    {
        long result = MathAlgorithms.Factorial(n);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(21)]
    public void Factorial_InvalidNumber_ThrowsException(int n)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => MathAlgorithms.Factorial(n));
    }

    [Fact]
    public void Fibonacci_Zero_ReturnsZero()
    {
        long[] result = MathAlgorithms.Fibonacci(0);

        Assert.Equal(new long[] { 0 }, result);
    }

    [Fact]
    public void Fibonacci_Five_ReturnsSequence()
    {
        long[] result = MathAlgorithms.Fibonacci(5);

        Assert.Equal(new long[] { 0, 1, 1, 2, 3, 5 }, result);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(93)]
    public void Fibonacci_InvalidNumber_ThrowsException(int n)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => MathAlgorithms.Fibonacci(n));
    }

    [Fact]
    public void TryCalculateFunction_ValidNumber_ReturnsTrue()
    {
        bool success = MathAlgorithms.TryCalculateFunction(
            1, out double result, out string error);

        Assert.True(success);
        Assert.True(double.IsFinite(result));
        Assert.Equal("", error);
    }

    [Fact]
    public void TryCalculateFunction_NearDiscontinuity_ReturnsFalse()
    {
        double x = Math.Sqrt(Math.PI / 2);

        bool success = MathAlgorithms.TryCalculateFunction(
            x, out double result, out string error);

        Assert.False(success);
        Assert.Equal(0, result);
        Assert.NotEmpty(error);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 2.718281)]
    [InlineData(2, 7.389056)]
    public void CalculateExpTaylor_ValidNumber_ReturnsApproximation(
        double x, double expected)
    {
        double result = MathAlgorithms.CalculateExpTaylor(x);

        Assert.Equal(expected, result, 0.00001);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void CalculateExpTaylor_InvalidNumber_ThrowsException(double x)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => MathAlgorithms.CalculateExpTaylor(x));
    }

    [Fact]
    public void CalculateExpTaylor_InvalidEpsilon_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => MathAlgorithms.CalculateExpTaylor(1, 0));
    }
}

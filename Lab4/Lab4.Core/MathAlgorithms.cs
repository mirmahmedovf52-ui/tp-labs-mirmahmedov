
using System;

namespace Lab4.Core;

public static class MathAlgorithms
{
    public static long Factorial(int n)
    {
        if (n < 0 || n > 20)
            throw new ArgumentOutOfRangeException(nameof(n));

        long result = 1;

        for (int i = 2; i <= n; i++)
        {
            result *= i;
        }

        return result;
    }

    public static long[] Fibonacci(int n)
    {
        if (n < 0 || n > 92)
            throw new ArgumentOutOfRangeException(nameof(n));

        long[] numbers = new long[n + 1];

        numbers[0] = 0;

        if (n >= 1)
        {
            numbers[1] = 1;
        }

        for (int i = 2; i <= n; i++)
        {
            numbers[i] = numbers[i - 1] + numbers[i - 2];
        }

        return numbers;
    }

    public static bool TryCalculateFunction(
        double x, out double result, out string error)
    {
        result = 0;
        error = "";

        double cosine = Math.Cos(x * x);

        if (Math.Abs(cosine) < 1e-12)
        {
            error = "тангенс x² не определён или близок к точке разрыва.";
            return false;
        }

        double exponent = Math.Tan(x * x) + Math.Atan(x);

        if (!double.IsFinite(exponent) ||
            exponent > 700 ||
            Math.Abs(15 - x) > 700)
        {
            error = "результат выходит за допустимый числовой диапазон.";
            return false;
        }

        double fifthRoot =
            Math.Sign(x - 5) * Math.Pow(Math.Abs(x - 5), 1.0 / 5.0);

        result = Math.Exp(exponent) * Math.Cosh(15 - x) - fifthRoot;

        if (!double.IsFinite(result))
        {
            error = "не удалось получить конечный результат.";
            return false;
        }

        return true;
    }

    public static double CalculateExpTaylor(
        double x, double epsilon = 1e-6)
    {
        if (!double.IsFinite(x))
            throw new ArgumentOutOfRangeException(nameof(x));

        if (!double.IsFinite(epsilon) || epsilon <= 0)
            throw new ArgumentOutOfRangeException(nameof(epsilon));

        double sum = 1.0;
        double term = 1.0;
        int count = 1;
        int n = 1;

        while (true)
        {
            double nextTerm = term * x / n;

            if (Math.Abs(nextTerm) <= epsilon)
            {
                break;
            }

            term = nextTerm;
            sum += term;
            count++;
            n++;

            if (count >= 100000)
            {
                throw new InvalidOperationException(
                    "Превышено максимальное число итераций.");
            }
        }

        return sum;
    }
}

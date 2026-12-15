
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static void Main(string[] args)
    {
        const int limit = 100_000_000;
        const int repetitions = 10;

        Console.WriteLine("Лабораторная работа №5");
        Console.WriteLine("Вариант 8");
        Console.WriteLine("Поиск простых чисел-палиндромов");
        Console.WriteLine();

        List<int> primes = GeneratePrimes((int)Math.Sqrt(limit));
        List<int> candidates = GeneratePalindromes(limit);

        Console.WriteLine($"Предел поиска: {limit:N0}");
        Console.WriteLine($"Количество кандидатов: {candidates.Count:N0}");
        Console.WriteLine();

        List<int> sequentialResult = FindSequential(candidates, primes);

        Stopwatch stopwatch = new Stopwatch();

        for (int i = 0; i < 2; i++)
        {
            FindSequential(candidates, primes);
        }

        stopwatch.Start();

        for (int i = 0; i < repetitions; i++)
        {
            FindSequential(candidates, primes);
        }

        stopwatch.Stop();

        double sequentialTime = stopwatch.Elapsed.TotalSeconds / repetitions;

        Console.WriteLine("Последовательный поиск завершён.");
        Console.WriteLine($"Среднее время: {sequentialTime:F6} сек.");
        Console.WriteLine($"Найдено чисел: {sequentialResult.Count}");
        Console.WriteLine();

        int[] threadCounts = { 1, 2, 4, 8 };
        List<int> parallelResult = new List<int>();

        Console.WriteLine("Параллельный поиск:");
        Console.WriteLine("-----------------------------------------");
        Console.WriteLine("Потоки | Время (сек.) | Ускорение");
        Console.WriteLine("-----------------------------------------");

        foreach (int threadCount in threadCounts)
        {
            FindParallel(candidates, primes, threadCount);

            stopwatch.Restart();

            for (int i = 0; i < repetitions; i++)
            {
                List<int> currentResult = FindParallel(
                    candidates,
                    primes,
                    threadCount);

                if (i == repetitions - 1)
                {
                    parallelResult = currentResult;
                }
            }

            stopwatch.Stop();

            double parallelTime = stopwatch.Elapsed.TotalSeconds / repetitions;
            double speedup = sequentialTime / parallelTime;

            Console.WriteLine(
                $"{threadCount,7} | {parallelTime,12:F6} | {speedup,9:F2}x");
        }

        Console.WriteLine("-----------------------------------------");
        Console.WriteLine();

        bool resultsMatch = sequentialResult.SequenceEqual(parallelResult);

        Console.WriteLine("Проверка результатов:");
        Console.WriteLine(resultsMatch
            ? "Результаты совпадают."
            : "ОШИБКА: результаты различаются!");

        Console.WriteLine();
        Console.WriteLine($"Количество найденных чисел: {sequentialResult.Count}");
        Console.WriteLine("10 наибольших простых чисел-палиндромов:");

        foreach (int number in sequentialResult.TakeLast(10).Reverse())
        {
            Console.WriteLine(number);
        }

        Console.WriteLine();
        Console.WriteLine("Нажмите любую клавишу для выхода.");
        Console.ReadKey();
    }

    static List<int> GeneratePalindromes(int limit)
    {
        List<int> result = new List<int>();

        for (int length = 1; length <= limit.ToString().Length; length++)
        {
            int halfLength = (length + 1) / 2;

            int start = (int)Math.Pow(10, halfLength - 1);
            int end = (int)Math.Pow(10, halfLength) - 1;

            if (length == 1)
            {
                start = 1;
            }

            for (int half = start; half <= end; half++)
            {
                string firstHalf = half.ToString();
                string secondHalf;

                if (length % 2 == 0)
                {
                    secondHalf = new string(firstHalf.Reverse().ToArray());
                }
                else
                {
                    secondHalf = new string(
                        firstHalf.Substring(0, firstHalf.Length - 1)
                            .Reverse()
                            .ToArray());
                }

                string palindromeText = firstHalf + secondHalf;

                if (long.TryParse(palindromeText, out long palindrome)
                    && palindrome <= limit)
                {
                    result.Add((int)palindrome);
                }
            }
        }

        return result;
    }

    static List<int> GeneratePrimes(int limit)
    {
        bool[] isPrime = new bool[limit + 1];

        for (int i = 2; i <= limit; i++)
        {
            isPrime[i] = true;
        }

        for (int i = 2; i <= limit / i; i++)
        {
            if (isPrime[i])
            {
                for (int j = i * i; j <= limit; j += i)
                {
                    isPrime[j] = false;
                }
            }
        }

        List<int> primes = new List<int>();

        for (int i = 2; i <= limit; i++)
        {
            if (isPrime[i])
            {
                primes.Add(i);
            }
        }

        return primes;
    }

    static bool IsPrime(int number, List<int> primes)
    {
        if (number < 2)
        {
            return false;
        }

        foreach (int prime in primes)
        {
            if (prime > number / prime)
            {
                break;
            }

            if (number % prime == 0)
            {
                return false;
            }
        }

        return true;
    }

    static List<int> FindSequential(
        List<int> candidates,
        List<int> primes)
    {
        List<int> result = new List<int>();

        foreach (int number in candidates)
        {
            if (IsPrime(number, primes))
            {
                result.Add(number);
            }
        }

        return result;
    }

    static List<int> FindParallel(
        List<int> candidates,
        List<int> primes,
        int threadCount)
    {
        bool[] results = new bool[candidates.Count];

        Parallel.For(
            0,
            candidates.Count,
            new ParallelOptions
            {
                MaxDegreeOfParallelism = threadCount
            },
            i =>
            {
                results[i] = IsPrime(candidates[i], primes);
            });

        List<int> result = new List<int>();

        for (int i = 0; i < candidates.Count; i++)
        {
            if (results[i])
            {
                result.Add(candidates[i]);
            }
        }

        return result;
    }
}

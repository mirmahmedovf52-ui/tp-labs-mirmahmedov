
using System.Diagnostics;
using System.Text;

const int N = 30_000;

var swTotal = Stopwatch.StartNew();

var rnd = new Random(42);
var buyers = new List<string>();
var amounts = new List<int>();

for (int i = 0; i < N; i++)
{
    buyers.Add("user" + rnd.Next(0, 5000));
    amounts.Add(rnd.Next(1, 10_000));
}

// 2. Список уникальных покупателей
var sw = Stopwatch.StartNew();
var unique = new HashSet<string>();

for (int i = 0; i < buyers.Count; i++)
{
    unique.Add(buyers[i]);
}

Console.WriteLine($"Уникальных покупателей: {unique.Count}  ({sw.ElapsedMilliseconds} мс)");

// 3. Текстовый отчёт
sw.Restart();

var report = new StringBuilder();

for (int i = 0; i < buyers.Count; i++)
{
    report.Append(buyers[i]);
    report.Append(';');
    report.Append(amounts[i]);
    report.AppendLine();
}

Console.WriteLine($"Отчёт: {report.Length} символов  ({sw.ElapsedMilliseconds} мс)");

// 4. Сортировка сумм
sw.Restart();
var sorted = new List<int>(amounts);
sorted.Sort();

Console.WriteLine($"Медианная сумма: {sorted[sorted.Count / 2]}  ({sw.ElapsedMilliseconds} мс)");

// 5. Сумма покупок каждого покупателя
sw.Restart();

var totals = new Dictionary<string, long>();

for (int i = 0; i < buyers.Count; i++)
{
    string buyer = buyers[i];

    if (totals.ContainsKey(buyer))
        totals[buyer] += amounts[i];
    else
        totals.Add(buyer, amounts[i]);
}

var maxBuyer = totals.MaxBy(t => t.Value).Key;

Console.WriteLine($"Максимум потратил: {maxBuyer}  ({sw.ElapsedMilliseconds} мс)");

Console.WriteLine($"ИТОГО: {swTotal.ElapsedMilliseconds} мс");

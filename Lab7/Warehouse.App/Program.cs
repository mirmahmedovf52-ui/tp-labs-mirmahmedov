
using System.Globalization;
using ConsoleTables;
using Warehouse.Core.Models;
using Warehouse.Core.Services;
using Warehouse.Core.Storage;

string dataDirectory = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "WarehouseApp");

InventoryService inventory = new(
    new FileInventoryStorage(dataDirectory));

bool isRunning = true;

while (isRunning)
{
    Console.Clear();

    Console.WriteLine("================================");
    Console.WriteLine("       СКЛАДСКОЙ УЧЁТ");
    Console.WriteLine("================================");
    Console.WriteLine("1. Добавить товар");
    Console.WriteLine("2. Приход товара");
    Console.WriteLine("3. Расход товара");
    Console.WriteLine("4. Список товаров");
    Console.WriteLine("5. Отчёт по складу");
    Console.WriteLine("6. Топ расходуемых товаров");
    Console.WriteLine("7. История операций");
    Console.WriteLine("0. Выход");
    Console.WriteLine("================================");

    Console.Write("Выберите действие: ");
    string? choice = Console.ReadLine();

    Console.Clear();

    try
    {
        switch (choice)
        {
            case "1":
                AddProduct();
                break;

            case "2":
                ReceiveProduct();
                break;

            case "3":
                ShipProduct();
                break;

            case "4":
                ShowProducts();
                break;

            case "5":
                ShowInventoryReport();
                break;

            case "6":
                ShowTopProducts();
                break;

            case "7":
                ShowMovements();
                break;

            case "0":
                isRunning = false;
                Console.WriteLine("Программа завершена.");
                break;

            default:
                Console.WriteLine("Неверный пункт меню.");
                break;
        }
    }
    catch (Exception exception)
    {
        Console.WriteLine($"Ошибка: {exception.Message}");
    }

    if (isRunning)
    {
        Console.WriteLine();
        Console.WriteLine("Нажмите любую клавишу для продолжения...");
        Console.ReadKey();
    }
}

void AddProduct()
{
    Console.WriteLine("ДОБАВЛЕНИЕ ТОВАРА");

    int id = ReadPositiveInt("ID товара: ");
    string name = ReadText("Название: ");
    decimal price = ReadNonNegativeDecimal("Цена: ");

    Product product = new(id, name, price);

    inventory.AddProduct(product);

    Console.WriteLine("Товар успешно добавлен.");
}

void ReceiveProduct()
{
    Console.WriteLine("ПРИХОД ТОВАРА");

    int id = ReadPositiveInt("ID товара: ");
    int quantity = ReadPositiveInt("Количество: ");

    inventory.ReceiveProduct(id, quantity);

    Console.WriteLine("Приход товара успешно оформлен.");
}

void ShipProduct()
{
    Console.WriteLine("РАСХОД ТОВАРА");

    int id = ReadPositiveInt("ID товара: ");
    int quantity = ReadPositiveInt("Количество: ");

    inventory.ShipProduct(id, quantity);

    Console.WriteLine("Расход товара успешно оформлен.");
}

void ShowProducts()
{
    Console.WriteLine("СПИСОК ТОВАРОВ");

    if (inventory.Products.Count == 0)
    {
        Console.WriteLine("Склад пока пуст.");
        return;
    }

    ConsoleTable table = new("ID", "Название", "Цена", "Количество");

    foreach (Product product in inventory.Products)
    {
        table.AddRow(
            product.Id,
            product.Name,
            product.Price,
            product.Quantity);
    }

    table.Write(Format.Alternative);
}

void ShowInventoryReport()
{
    Console.WriteLine("ОТЧЁТ ПО СКЛАДУ");

    var report = inventory.GetInventoryReport();

    Console.WriteLine($"Количество видов товаров: {report.TotalProductTypes}");
    Console.WriteLine($"Общее количество единиц: {report.TotalQuantity}");
    Console.WriteLine($"Общая стоимость запасов: {report.TotalStockValue}");

    Console.WriteLine();
    Console.WriteLine("Остатки товаров:");

    if (report.Products.Count == 0)
    {
        Console.WriteLine("Данные отсутствуют.");
        return;
    }

    ConsoleTable table = new("ID", "Название", "Количество");

    foreach (Product product in report.Products)
    {
        table.AddRow(product.Id, product.Name, product.Quantity);
    }

    table.Write(Format.Alternative);
}

void ShowTopProducts()
{
    Console.WriteLine("ТОП РАСХОДУЕМЫХ ТОВАРОВ");

    int count = ReadPositiveInt("Количество позиций: ");

    var products = inventory.GetTopProductsByExpense(count);

    if (products.Count == 0)
    {
        Console.WriteLine("Операции расхода отсутствуют.");
        return;
    }

    ConsoleTable table = new("ID", "Название", "Всего списано");

    foreach (var product in products)
    {
        table.AddRow(
            product.ProductId,
            product.ProductName,
            product.TotalQuantity);
    }

    table.Write(Format.Alternative);
}

void ShowMovements()
{
    Console.WriteLine("ИСТОРИЯ ОПЕРАЦИЙ");

    if (inventory.Movements.Count == 0)
    {
        Console.WriteLine("Операции отсутствуют.");
        return;
    }

    ConsoleTable table = new(
        "ID операции",
        "ID товара",
        "Тип",
        "Количество",
        "Дата");

    foreach (StockMovement movement in inventory.Movements)
    {
        string type = movement.Type == MovementType.Income
            ? "Приход"
            : "Расход";

        table.AddRow(
            movement.Id,
            movement.ProductId,
            type,
            movement.Quantity,
            movement.Date.ToString("dd.MM.yyyy HH:mm:ss"));
    }

    table.Write(Format.Alternative);
}

string ReadText(string message)
{
    while (true)
    {
        Console.Write(message);
        string? value = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(value))
            return value.Trim();

        Console.WriteLine("Поле не может быть пустым.");
    }
}

int ReadPositiveInt(string message)
{
    while (true)
    {
        Console.Write(message);
        string? value = Console.ReadLine();

        if (int.TryParse(value, out int number) && number > 0)
            return number;

        Console.WriteLine("Введите положительное целое число.");
    }
}

decimal ReadNonNegativeDecimal(string message)
{
    while (true)
    {
        Console.Write(message);
        string? value = Console.ReadLine();

        if (decimal.TryParse(
            value,
            NumberStyles.Number,
            CultureInfo.CurrentCulture,
            out decimal number) && number >= 0)
        {
            return number;
        }

        Console.WriteLine("Введите корректную неотрицательную цену.");
    }
}

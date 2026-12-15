
using System.Net.Sockets;

string host = "localhost";
int port = 5555;

Console.Write("Адрес сервера (Enter = localhost): ");
string? inputHost = Console.ReadLine();

if (!string.IsNullOrWhiteSpace(inputHost))
{
    host = inputHost.Trim();
}

if (args.Length > 0)
{
    if (!int.TryParse(args[0], out port) || port < 5000 || port > 60000)
    {
        Console.WriteLine("Укажите корректный порт от 5000 до 60000.");
        return;
    }
}

while (true)
{
    Console.Write("Ваш ник: ");
    string? nick = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(nick))
    {
        Console.WriteLine("Ник не может быть пустым.");
        continue;
    }

    try
    {
        using TcpClient client = new TcpClient();

        await client.ConnectAsync(host, port);

        NetworkStream stream = client.GetStream();
        StreamReader reader = new StreamReader(stream);
        StreamWriter writer = new StreamWriter(stream)
        {
            AutoFlush = true
        };

        await writer.WriteLineAsync(nick);

        string? response = await reader.ReadLineAsync();

        if (response == "TAKEN")
        {
            Console.WriteLine("Этот ник уже занят. Придумайте другой.");
            continue;
        }

        if (response == "INVALID")
        {
            Console.WriteLine("Некорректный ник. Максимум 20 символов, без пробелов.");
            continue;
        }

        if (response != "OK")
        {
            Console.WriteLine("Сервер отклонил подключение.");
            return;
        }

        Console.WriteLine($"Вы подключились к чату под ником {nick}.");
        Console.WriteLine("Команды:");
        Console.WriteLine("/list — список пользователей");
        Console.WriteLine("/w ник текст — личное сообщение");
        Console.WriteLine("/exit — выход из чата");

        await RunChatAsync(reader, writer);

        return;
    }
    catch (SocketException)
    {
        Console.WriteLine("Не удалось подключиться к серверу. Проверьте адрес и порт.");
        return;
    }
    catch (IOException)
    {
        Console.WriteLine("Соединение с сервером потеряно.");
        return;
    }
}

async Task RunChatAsync(StreamReader reader, StreamWriter writer)
{
    Task receiveTask = Task.Run(async () =>
    {
        try
        {
            string? line;

            while ((line = await reader.ReadLineAsync()) != null)
            {
                Console.WriteLine(line);
            }
        }
        catch (IOException)
        {
        }
    });

    while (true)
    {
        string? message = Console.ReadLine();

        if (message == null)
        {
            break;
        }

        await writer.WriteLineAsync(message);

        if (message == "/exit")
        {
            break;
        }
    }

    await writer.FlushAsync();
}

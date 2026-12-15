
using System.Net;
using System.Net.Sockets;
using System.Text;

int port = 5555;

if (args.Length > 0)
{
    if (!int.TryParse(args[0], out port) || port < 5000 || port > 60000)
    {
        Console.WriteLine("Укажите корректный порт от 5000 до 60000.");
        return;
    }
}

List<ClientInfo> clients = new List<ClientInfo>();
object lockObj = new object();
object logLock = new object();

TcpListener listener = new TcpListener(IPAddress.Any, port);

listener.Start();

Console.WriteLine($"Сервер запущен на порту {port}.");
Console.WriteLine("Для остановки нажмите Ctrl+C.");

Log("Сервер запущен.");

while (true)
{
    TcpClient client = await listener.AcceptTcpClientAsync();
    _ = HandleClientAsync(client);
}

async Task HandleClientAsync(TcpClient client)
{
    string endpoint = client.Client.RemoteEndPoint?.ToString() ?? "неизвестно";
    ClientInfo? currentClient = null;

    try
    {
        NetworkStream stream = client.GetStream();

        using StreamReader reader = new StreamReader(stream, Encoding.UTF8, false, 1024, true);
        using StreamWriter writer = new StreamWriter(stream, Encoding.UTF8, 1024, true)
        {
            AutoFlush = true
        };

        string? nick = await reader.ReadLineAsync();

        if (string.IsNullOrWhiteSpace(nick))
        {
            await writer.WriteLineAsync("ERROR");
            return;
        }

        nick = nick.Trim();

        if (nick.Length > 20 || nick.Contains(' '))
        {
            await writer.WriteLineAsync("INVALID");
            return;
        }

        currentClient = new ClientInfo(nick, writer);

        lock (lockObj)
        {
            if (clients.Any(c => c.Nick.Equals(nick, StringComparison.OrdinalIgnoreCase)))
            {
                currentClient = null;
            }
            else
            {
                clients.Add(currentClient);
            }
        }

        if (currentClient == null)
        {
            await writer.WriteLineAsync("TAKEN");
            return;
        }

        await writer.WriteLineAsync("OK");

        Console.WriteLine($"{DateTime.Now:HH:mm:ss} {nick} подключился ({endpoint})");
        Log($"{nick} подключился ({endpoint})");

        await BroadcastAsync($"*** {nick} вошёл в чат ***");

        string? line;

        while ((line = await reader.ReadLineAsync()) != null)
        {
            if (line == "/exit")
            {
                break;
            }

            if (line == "/list")
            {
                List<string> names;

                lock (lockObj)
                {
                    names = clients.Select(c => c.Nick).ToList();
                }

                await SendAsync(currentClient, "Пользователи в чате: " + string.Join(", ", names));
                continue;
            }

            if (line.StartsWith("/w "))
            {
                string[] parts = line.Split(' ', 3);

                if (parts.Length < 3 || string.IsNullOrWhiteSpace(parts[2]))
                {
                    await SendAsync(currentClient, "Использование: /w ник текст");
                    continue;
                }

                ClientInfo? recipient;

                lock (lockObj)
                {
                    recipient = clients.FirstOrDefault(c =>
                        c.Nick.Equals(parts[1], StringComparison.OrdinalIgnoreCase));
                }

                if (recipient == null)
                {
                    await SendAsync(currentClient, "Пользователь не найден.");
                    continue;
                }

                string privateMessage = $"[Личное сообщение] {nick}: {parts[2]}";

                await SendAsync(recipient, privateMessage);
                await SendAsync(currentClient, $"[Личное сообщение для {recipient.Nick}] {parts[2]}");

                Log($"Личное сообщение: {nick} -> {recipient.Nick}: {parts[2]}");
                continue;
            }

            string message = $"[{DateTime.Now:HH:mm:ss}] {nick}: {line}";

            Console.WriteLine(message);
            Log(message);

            await BroadcastAsync(message);
        }
    }
    catch (IOException)
    {
        Console.WriteLine($"Соединение с {endpoint} прервано.");
    }
    catch (SocketException)
    {
        Console.WriteLine($"Ошибка соединения с {endpoint}.");
    }
    finally
    {
        if (currentClient != null)
        {
            lock (lockObj)
            {
                clients.Remove(currentClient);
            }

            Console.WriteLine($"{DateTime.Now:HH:mm:ss} {currentClient.Nick} отключился");
            Log($"{currentClient.Nick} отключился");

            await BroadcastAsync($"*** {currentClient.Nick} покинул чат ***");

            currentClient.Lock.Dispose();
        }

        client.Close();
    }
}

async Task BroadcastAsync(string message)
{
    List<ClientInfo> snapshot;

    lock (lockObj)
    {
        snapshot = clients.ToList();
    }

    foreach (ClientInfo currentClient in snapshot)
    {
        await SendAsync(currentClient, message);
    }
}

async Task SendAsync(ClientInfo client, string message)
{
    await client.Lock.WaitAsync();

    try
    {
        await client.Writer.WriteLineAsync(message);
    }
    catch (IOException)
    {
    }
    finally
    {
        client.Lock.Release();
    }
}

void Log(string message)
{
    lock (logLock)
    {
        string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
        File.AppendAllText("chat.log", entry + Environment.NewLine);
    }
}

class ClientInfo
{
    public string Nick { get; }
    public StreamWriter Writer { get; }
    public SemaphoreSlim Lock { get; }

    public ClientInfo(string nick, StreamWriter writer)
    {
        Nick = nick;
        Writer = writer;
        Lock = new SemaphoreSlim(1, 1);
    }
}

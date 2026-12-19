
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;

class Program
{
    static ConcurrentDictionary<string, ClientConnection> clients =
        new(StringComparer.OrdinalIgnoreCase);

    static readonly object logLock = new();

    static async Task Main(string[] args)
    {
        int port = 5555;

        if (args.Length > 0 &&
            (!int.TryParse(args[0], out port) || port < 1 || port > 65535))
        {
            Console.WriteLine("Некорректный номер порта.");
            return;
        }

        var listener = new TcpListener(IPAddress.Any, port);
        listener.Start();

        Console.WriteLine($"Сервер запущен на порту {port}.");
        Console.WriteLine("Для остановки нажмите Ctrl+C.");

        while (true)
        {
            try
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                _ = HandleClientAsync(client);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка подключения: {ex.Message}");
            }
        }
    }

    static async Task HandleClientAsync(TcpClient client)
    {
        string? nick = null;
        ClientConnection? connection = null;

        try
        {
            using (client)
            {
                var stream = client.GetStream();
                using var reader = new StreamReader(stream);
                using var writer = new StreamWriter(stream)
                {
                    AutoFlush = true
                };

                nick = await reader.ReadLineAsync();

                if (string.IsNullOrWhiteSpace(nick))
                    return;

                nick = nick.Trim();

                if (nick.Length > 20 || nick.StartsWith('/'))
                {
                    await writer.WriteLineAsync("INVALID");
                    return;
                }

                connection = new ClientConnection(writer);

                if (!clients.TryAdd(nick, connection))
                {
                    await writer.WriteLineAsync("TAKEN");
                    return;
                }

                await writer.WriteLineAsync("OK");

                Console.WriteLine($"{nick} подключился.");
                Log($"{nick} подключился.");

                await BroadcastAsync($"*** {nick} вошёл в чат ***");

                string? line;

                while ((line = await reader.ReadLineAsync()) != null)
                {
                    if (line == "/exit")
                        break;

                    if (line == "/list")
                    {
                        string users = string.Join(", ", clients.Keys.OrderBy(x => x));
                        await connection.SendAsync($"Пользователи онлайн: {users}");
                        continue;
                    }

                    if (line.StartsWith("/w "))
                    {
                        string[] parts = line.Split(' ', 3);

                        if (parts.Length < 3)
                        {
                            await connection.SendAsync("Использование: /w ник текст");
                            continue;
                        }

                        if (clients.TryGetValue(parts[1], out var recipient))
                        {
                            await recipient.SendAsync($"[ЛС от {nick}]: {parts[2]}");
                            await connection.SendAsync($"[ЛС для {parts[1]}]: {parts[2]}");
                            Log($"Личное сообщение: {nick} -> {parts[1]}: {parts[2]}");
                        }
                        else
                        {
                            await connection.SendAsync("Пользователь не найден.");
                        }

                        continue;
                    }

                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        string message = $"[{DateTime.Now:HH:mm:ss}] {nick}: {line}";
                        Console.WriteLine(message);
                        Log(message);
                        await BroadcastAsync(message);
                    }
                }
            }
        }
        catch (IOException)
        {
            Console.WriteLine($"Соединение с {nick} прервано.");
        }
        catch (SocketException)
        {
            Console.WriteLine($"Сетевая ошибка: {nick}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка клиента {nick}: {ex.Message}");
        }
        finally
        {
            if (nick != null && connection != null)
            {
                clients.TryRemove(nick, out _);
                connection.Dispose();

                Console.WriteLine($"{nick} отключился.");
                Log($"{nick} отключился.");

                await BroadcastAsync($"*** {nick} покинул чат ***");
            }
        }
    }

    static async Task BroadcastAsync(string message)
    {
        foreach (var client in clients.Values)
        {
            try
            {
                await client.SendAsync(message);
            }
            catch
            {
            }
        }
    }

    static void Log(string message)
    {
        lock (logLock)
        {
            File.AppendAllText(
                "chat.log",
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
        }
    }
}

class ClientConnection
{
    private readonly StreamWriter writer;
    private readonly SemaphoreSlim semaphore = new(1, 1);

    public ClientConnection(StreamWriter writer)
    {
        this.writer = writer;
    }

    public async Task SendAsync(string message)
    {
        await semaphore.WaitAsync();

        try
        {
            await writer.WriteLineAsync(message);
        }
        finally
        {
            semaphore.Release();
        }
    }

    public void Dispose()
    {
        semaphore.Dispose();
    }
}


using System.Net.Sockets;

Console.WriteLine("=== TCP ЧАТ ===");

Console.Write("Адрес сервера (Enter = localhost): ");
string host = Console.ReadLine() ?? "";

if (string.IsNullOrWhiteSpace(host))
    host = "localhost";

using TcpClient client = new();

try
{
    await client.ConnectAsync(host, 5555);
}
catch
{
    Console.WriteLine("Не удалось подключиться к серверу.");
    return;
}

using NetworkStream stream = client.GetStream();
using StreamReader reader = new(stream);
using StreamWriter writer = new(stream) { AutoFlush = true };

while (true)
{
    Console.Write("Введите ник: ");
    string nick = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(nick))
    {
        Console.WriteLine("Ник не может быть пустым.");
        continue;
    }

    await writer.WriteLineAsync(nick);

    string? response = await reader.ReadLineAsync();

    if (response == "OK")
    {
        Console.WriteLine($"Вы вошли в чат как {nick}.");
        break;
    }

    if (response == "TAKEN")
    {
        Console.WriteLine("Этот ник уже занят. Попробуйте другой.");
        continue;
    }

    Console.WriteLine("Некорректный ник.");
}

using CancellationTokenSource cts = new();

Task receiveTask = Task.Run(async () =>
{
    try
    {
        while (!cts.Token.IsCancellationRequested)
        {
            string? message = await reader.ReadLineAsync(cts.Token);

            if (message == null)
                break;

            Console.WriteLine();
            Console.WriteLine(message);
            Console.Write("> ");
        }
    }
    catch (IOException)
    {
        Console.WriteLine("Соединение с сервером потеряно.");
    }
    catch (OperationCanceledException)
    {
    }
});

Console.WriteLine();
Console.WriteLine("Команды:");
Console.WriteLine("/list — список пользователей");
Console.WriteLine("/w ник текст — личное сообщение");
Console.WriteLine("/exit — выход");
Console.WriteLine();

while (true)
{
    Console.Write("> ");

    string? message = Console.ReadLine();

    if (message == null)
        break;

    await writer.WriteLineAsync(message);

    if (message == "/exit")
        break;
}

cts.Cancel();
client.Close();

try
{
    await receiveTask;
}
catch
{
}

Console.WriteLine("Вы отключились от чата.");

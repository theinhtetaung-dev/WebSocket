using Microsoft.AspNetCore.SignalR.Client;

const string serverUrl = "http://localhost:5067/chatHub";

Console.Write("Enter your name: ");
string? userName = Console.ReadLine();

while (string.IsNullOrWhiteSpace(userName))
{
    Console.Write("Name cannot be empty. Enter your name: ");
    userName = Console.ReadLine();
}

await using var connection = new HubConnectionBuilder()
    .WithUrl(serverUrl)
    .WithAutomaticReconnect()
    .Build();

connection.On<string, string>("ReceiveMessage", ReceiveMessage);

connection.Reconnecting += ConnectionReconnecting;

connection.Reconnected += ConnectionReconnected;

try
{
    await connection.StartAsync();

    Console.WriteLine($"Connected to the chat server, {userName}!");
    Console.WriteLine("Type a message and press Enter. Type /exit to leave.");

    while (true)
    {
        Console.Write("- ");
        string? message = Console.ReadLine();

        if (message == "/exit")
        {
            break;
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            continue;
        }

        await connection.InvokeAsync("SendMessage", userName, message);
    }

    await connection.StopAsync();
    Console.WriteLine("You left the chat.");
}
catch (Exception exception)
{
    Console.WriteLine($"Chat operation failed: {exception.Message}");
    Console.WriteLine("Make sure the chat server is running.");
}

static void ReceiveMessage(string user, string message)
{
    Console.WriteLine($"\n{user}: {message}");
    Console.Write("- ");
}

static Task ConnectionReconnecting(Exception? error)
{
    Console.WriteLine("\nConnection lost. Reconnecting...");
    return Task.CompletedTask;
}

static Task ConnectionReconnected(string? connectionId)
{
    Console.WriteLine("\nReconnected to the server.");
    Console.Write("- ");
    return Task.CompletedTask;
}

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

connection.On<string, string>("ReceiveMessage", (user, message) =>
{
    Console.WriteLine($"\n{user}: {message}");
    Console.Write("> ");
});

connection.Reconnecting += error =>
{
    Console.WriteLine("\nConnection lost. Reconnecting...");
    return Task.CompletedTask;
};

connection.Reconnected += connectionId =>
{
    Console.WriteLine("\nReconnected to the server.");
    Console.Write("> ");
    return Task.CompletedTask;
};

try
{
    await connection.StartAsync();
}
catch (Exception exception)
{
    Console.WriteLine($"Could not connect to the server: {exception.Message}");
    Console.WriteLine("Make sure the chat server is running.");
    return;
}

Console.WriteLine($"Connected to the chat server, {userName}!");
Console.WriteLine("Type a message and press Enter. Type /exit to leave.");

while (true)
{
    Console.Write("> ");
    string? message = Console.ReadLine();

    if (string.Equals(message, "/exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    if (string.IsNullOrWhiteSpace(message))
    {
        continue;
    }

    try
    {
        await connection.InvokeAsync("SendMessage", userName, message);
    }
    catch (Exception exception)
    {
        Console.WriteLine($"Could not send the message: {exception.Message}");
    }
}

await connection.StopAsync();
Console.WriteLine("You left the chat.");

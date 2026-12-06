using WebSocket.ChatWebAPI;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddControllers();

var app = builder.Build();

app.MapHub<ChatHub>("/chatHub");
app.MapControllers();

app.Run();

using WebSocket.ChatWebAPI;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddControllers();
builder.Services.AddCors(ConfigureCors);

var app = builder.Build();

app.UseCors("MvcClients");

app.MapHub<ChatHub>("/chatHub");
app.MapControllers();

app.Run();

static void ConfigureCors(Microsoft.AspNetCore.Cors.Infrastructure.CorsOptions options)
{
    options.AddPolicy("MvcClients", ConfigureMvcClientsPolicy);
}

static void ConfigureMvcClientsPolicy(Microsoft.AspNetCore.Cors.Infrastructure.CorsPolicyBuilder policy)
{
    policy.WithOrigins("http://localhost:5270", "https://localhost:7195",
                       "http://localhost:5111", "https://localhost:7262")
          .AllowAnyHeader()
          .AllowAnyMethod()
          .AllowCredentials();
}

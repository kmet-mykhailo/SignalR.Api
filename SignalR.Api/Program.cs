using Microsoft.AspNetCore.SignalR;
using SignalR.Api.Hubs;
using SignalR.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();

builder.Services.AddCors(options =>
{
    options.AddPolicy("qwerty", policy =>
    {
        policy.WithOrigins("http://127.0.0.1:44362") // your frontend origin
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // important for SignalR + cookies/auth
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsProduction() || app.Environment.IsStaging())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("qwerty");

app.UseHttpsRedirection();

app.MapHub<NotificationHub>("/my-hub");

app.MapPost("/broadcast", async (Message message, IHubContext<NotificationHub> context) =>
{
    await context.Clients.All.SendAsync(message.MessageType, message);
})
.WithOpenApi();

app.MapGet("/ping", () => Results.Ok("pong"));

app.Run();

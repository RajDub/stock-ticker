using StockTicker.Hubs;
using StockTicker.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR(options =>
{
    //options.EnableDetailedErrors = true;        // dev only
    //options.KeepAliveInterval = TimeSpan.FromSeconds(15);
    //options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
    //options.MaximumReceiveMessageSize = 32 * 1024; // 32KB
});
builder.Services.AddSingleton<StockBroadcastService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<StockBroadcastService>());



builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

app.UseCors();

// Endpoint to serve initial stock data
app.MapGet("/api/stocks", (StockBroadcastService svc) => svc.GetCurrentStocks());

app.MapHub<StockHub>("/hubs/stocks");

app.Run();

using Microsoft.AspNetCore.SignalR;
using StockTicker.Hubs;
using StockTicker.Models;

namespace StockTicker.Services;

public class StockBroadcastService : BackgroundService
{
    private readonly IHubContext<StockHub, IStockClient> _hubContext;
    private readonly ILogger<StockBroadcastService> _logger;
    private readonly Random _random = new();

    private readonly List<Stock> _stocks = new()
    {
        new Stock { Id = 1,  Name = "AAPL",  Price = 182.50m, UpdatedAt = DateTime.UtcNow },
        new Stock { Id = 2,  Name = "MSFT",  Price = 415.20m, UpdatedAt = DateTime.UtcNow },
        new Stock { Id = 3,  Name = "GOOGL", Price = 175.80m, UpdatedAt = DateTime.UtcNow },
        new Stock { Id = 4,  Name = "AMZN",  Price = 201.30m, UpdatedAt = DateTime.UtcNow },
        new Stock { Id = 5,  Name = "NVDA",  Price = 875.60m, UpdatedAt = DateTime.UtcNow },
        new Stock { Id = 6,  Name = "TSLA",  Price = 245.10m, UpdatedAt = DateTime.UtcNow },
        new Stock { Id = 7,  Name = "META",  Price = 510.40m, UpdatedAt = DateTime.UtcNow },
        new Stock { Id = 8,  Name = "NFLX",  Price = 638.90m, UpdatedAt = DateTime.UtcNow },
        new Stock { Id = 9,  Name = "ORCL",  Price = 142.75m, UpdatedAt = DateTime.UtcNow },
        new Stock { Id = 10, Name = "AMD",   Price = 168.20m, UpdatedAt = DateTime.UtcNow },
        new Stock { Id = 11, Name = "TEST",   Price = 100, UpdatedAt = DateTime.UtcNow },
    };

    public StockBroadcastService(IHubContext<StockHub, IStockClient> hubContext, ILogger<StockBroadcastService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    // Called by the hub on first load to give clients initial data
    public List<Stock> GetCurrentStocks() => _stocks.ToList();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
            UpdatePrices();
            // await _hubContext.Clients.Group("subscribers").SendAsync("PriceUpdate", _stocks, stoppingToken);
            await _hubContext.Clients.Group("subscribers").PriceUpdate(_stocks) ;
        }
    }

    private void UpdatePrices()
    {
        foreach (var stock in _stocks.Where(s => s.Name!= "TEST"))
        {
            // Random walk: ±0.5% per tick
            double changePct = (_random.NextDouble() - 0.5) * 0.01;
            stock.Price = Math.Round(stock.Price * (1 + (decimal)changePct), 2);
            stock.UpdatedAt = DateTime.UtcNow;
        }
    }
}

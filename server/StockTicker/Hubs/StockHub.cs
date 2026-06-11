using Microsoft.AspNetCore.SignalR;
using StockTicker.Models;

namespace StockTicker.Hubs;


public interface IStockClient
{
    Task Subscribed();
    Task Unsubscribed();
    Task PriceUpdate(IEnumerable<Stock> stocks);
}


public class StockHub : Hub<IStockClient>
{
    public async Task Subscribe()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "subscribers");
        await Clients.Caller.Subscribed(); 
    }

    public async Task Unsubscribe()
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, "subscribers");
        await Clients.Caller.Unsubscribed();
    }
}

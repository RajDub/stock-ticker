
Stock Ticker — SignalR + React/TypeScript
Real-time stock price updates via SignalR. Subscribe/Unsubscribe controls live updates.
Prices update every second on the server with a small random walk.
Project Structure

stock-ticker/
├── server/StockTicker/        # .NET 8 Web API + SignalR
│   ├── Hubs/StockHub.cs       # SignalR hub (Subscribe / Unsubscribe)
│   ├── Models/Stock.cs        # Stock model
│   ├── Services/StockBroadcastService.cs  # Background timer, price updates
│   └── Program.cs
│
└── client/                    # React 18 + TypeScript + Vite
    └── src/
        ├── useStockHub.ts     # SignalR connection hook
        ├── App.tsx            # Main UI
        └── App.css

Running
Server (Terminal 1)
cd server/StockTicker
dotnet run

# Listens on http://localhost:5000

Client (Terminal 2)
```bash
cd client
npm install
npm run dev
# Opens http://localhost:5173

How it works
On load, the client fetches initial stock data from `GET /api/stocks`
A SignalR connection is established to `/hubs/stocks`
Click Subscribe → server adds the connection to the `"subscribers"` group
The `StockBroadcastService` (BackgroundService) fires every 1 second, applies a
±0.5% random walk to each price, and broadcasts `PriceUpdate` to all subscribers
Click Unsubscribe → connection is removed from the group, updates stop
Price colour coding
 Green flash = price went up vs previous tick
 Red flash = price went down vs previous tick

Suggested Improvments:

Client:
Move to useReducer puts all related state into one object and one update function. 
Trend persistence with ▲/▼ arrows

Server:
Right now StockBroadcastService owns the list of stock- A dedicated StockRepository
Every tick the server sends the full list of 10 stocks to every subscriber, even if only 3 prices actually move
Log Client subscriptions- How many subscribed
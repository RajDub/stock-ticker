import { useStockHub } from './useStockHub'
import type { Stock } from './types'
import './App.css'

function PriceCell({ stock, prev }: { stock: Stock; prev: number | undefined }) {
  const changed = prev !== undefined && prev !== stock.price
  const up = prev !== undefined && stock.price > prev
  const down = prev !== undefined && stock.price < prev
  return (
    <span className={`price ${changed ? (up ? 'up' : down ? 'down' : '') : ''}`}>
      ${stock.price.toFixed(2)}
    </span>
  )
}

function formatTime(iso: string) {
  return new Date(iso).toLocaleTimeString('en-GB', { hour12: false })
}

export default function App() {
  const { stocks, subscribed, connected, prevPrices, subscribe, unsubscribe } = useStockHub()

  return (
    <div className="app">
      <header className="header">
        <div className="header-left">
          <h1>Stock Ticker</h1>
          <span className={`conn-badge ${connected ? 'conn-ok' : 'conn-err'}`}>
            {connected ? 'Connected' : 'Disconnected'}
          </span>
        </div>
        <div className="controls">
          <button
            className="btn btn-subscribe"
            onClick={subscribe}
            disabled={subscribed || !connected}
          >
            Subscribe
          </button>
          <button
            className="btn btn-unsubscribe"
            onClick={unsubscribe}
            disabled={!subscribed || !connected}
          >
            Unsubscribe
          </button>
          <span className={`status-pill ${subscribed ? 'live' : 'idle'}`}>
            {subscribed ? '● LIVE' : '○ IDLE'}
          </span>
        </div>
      </header>

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>Name</th>
              <th>Price</th>
              <th>Updated At</th>
            </tr>
          </thead>
          <tbody>
            {stocks.map((stock: Stock) => (
              <tr key={stock.id}>
                <td className="id-col">{stock.id}</td>
                <td className="name-col">{stock.name}</td>
                <td className="price-col">
                  <PriceCell stock={stock} prev={prevPrices[stock.id]} />
                </td>
                <td className="time-col">{formatTime(stock.updatedAt)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}

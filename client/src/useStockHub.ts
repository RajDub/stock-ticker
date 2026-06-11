import { useEffect, useRef, useState, useCallback } from 'react'
import * as signalR from '@microsoft/signalr'
import type { Stock } from './types'

const HUB_URL = 'http://localhost:53700/hubs/stocks'
const API_URL = 'http://localhost:53700/api/stocks'

export function useStockHub() {
  const [stocks, setStocks] = useState<Stock[]>([])
  const [subscribed, setSubscribed] = useState(false)
  const [connected, setConnected] = useState(false)
  const [prevPrices, setPrevPrices] = useState<Record<number, number>>({})
  const connectionRef = useRef<signalR.HubConnection | null>(null)

  // Load initial stocks from REST
  useEffect(() => {
    fetch(API_URL)
      .then(r => r.json())
      .then((data: Stock[]) => {
        setStocks(data)
        const map: Record<number, number> = {}
        data.forEach(s => { map[s.id] = s.price })
        setPrevPrices(map)
      })
      .catch(console.error)
  }, [])

  // Setup SignalR connection once
  useEffect(() => {
    const connection = new signalR.HubConnectionBuilder()
      .withUrl(HUB_URL)
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Warning)
      .build()

    connection.on('PriceUpdate', (updatedStocks: Stock[]) => {
      setStocks(prev => {
          setPrevPrices(prev.reduce((acc, s) => ({ ...acc, [s.id]: s.price }), {} as Record<number, number>))
          return updatedStocks
      })
    })

    connection.on('Subscribed', () => setSubscribed(true))
    connection.on('Unsubscribed', () => setSubscribed(false))

    connection.onreconnected(() => setConnected(true))
    connection.onclose(() => setConnected(false))

    connection.start()
      .then(() => setConnected(true))
      .catch(console.error)

    connectionRef.current = connection

    return () => {
      connection.stop()
    }
  }, [])

  const subscribe = useCallback(async () => {
    if (connectionRef.current?.state === signalR.HubConnectionState.Connected) {
      await connectionRef.current.invoke('Subscribe')
    }
  }, [])

  const unsubscribe = useCallback(async () => {
    if (connectionRef.current?.state === signalR.HubConnectionState.Connected) {
      await connectionRef.current.invoke('Unsubscribe')
    }
  }, [])

  return { stocks, subscribed, connected, prevPrices, subscribe, unsubscribe }
}

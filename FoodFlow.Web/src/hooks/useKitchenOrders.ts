import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr'
import { useCallback, useEffect, useState } from 'react'
import { API_URL, getToken } from '../api/client'
import { kitchenService } from '../services/orderService'
import type { OrderResponse } from '../types'

export function useKitchenOrders() {
  const [orders, setOrders] = useState<OrderResponse[]>([])
  const [connectionStatus, setConnectionStatus] = useState('Conectando')

  const load = useCallback(async () => {
    setOrders(await kitchenService.listOrders())
  }, [])

  useEffect(() => {
    load()
    const connection = new HubConnectionBuilder()
      .withUrl(`${API_URL}/hubs/orders`, { accessTokenFactory: () => getToken() ?? '' })
      .configureLogging(LogLevel.Information)
      .withAutomaticReconnect()
      .build()

    connection.on('OrderCreated', load)
    connection.on('OrderStatusChanged', load)
    connection.on('KitchenOrderUpdated', load)
    connection
      .start()
      .then(() => setConnectionStatus('Online'))
      .catch(() => setConnectionStatus('Offline'))

    return () => {
      connection.stop()
    }
  }, [load])

  return { orders, connectionStatus, reload: load }
}

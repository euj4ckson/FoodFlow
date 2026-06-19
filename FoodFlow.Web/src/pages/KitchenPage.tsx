import { CheckCircle2, ChefHat } from 'lucide-react'
import { useMemo, useState } from 'react'
import { Alert, EmptyState, Page, RefreshButton, StatusBadge, StatusPill } from '../components/ui'
import { useKitchenOrders } from '../hooks/useKitchenOrders'
import { kitchenService } from '../services/orderService'
import type { OrderResponse, OrderStatus } from '../types'
import { orderStatusLabels } from '../utils/orders'

const kitchenStatuses: OrderStatus[] = ['Received', 'Accepted', 'InPreparation', 'Ready']

export function KitchenPage() {
  const { orders, connectionStatus, reload } = useKitchenOrders()
  const [busyOrderId, setBusyOrderId] = useState<string | null>(null)
  const [error, setError] = useState('')
  const groupedOrders = useMemo(
    () =>
      kitchenStatuses.map((status) => ({
        status,
        orders: orders.filter((order) => order.status === status),
      })),
    [orders],
  )

  async function start(order: OrderResponse) {
    setBusyOrderId(order.id)
    setError('')
    try {
      await kitchenService.startPreparation(order.id)
      await reload()
    } catch {
      setError('Nao foi possivel iniciar o preparo.')
    } finally {
      setBusyOrderId(null)
    }
  }

  async function ready(order: OrderResponse) {
    setBusyOrderId(order.id)
    setError('')
    try {
      await kitchenService.markReady(order.id)
      await reload()
    } catch {
      setError('Nao foi possivel marcar o pedido como pronto.')
    } finally {
      setBusyOrderId(null)
    }
  }

  return (
    <Page
      title="Cozinha"
      description="Fila em tempo real para preparo, pronta para tablet no balcao ou monitor na cozinha."
      action={
        <div className="toolbar">
          <StatusPill tone={connectionStatus === 'Online' ? 'ok' : 'muted'}>{connectionStatus}</StatusPill>
          <RefreshButton onClick={reload} />
        </div>
      }
    >
      {error && <Alert tone="error">{error}</Alert>}
      {!orders.length && <EmptyState title="Fila vazia" message="Pedidos aceitos e em preparo aparecerao aqui automaticamente." />}
      <section className="kitchen-board">
        {groupedOrders.map((group) => (
          <div key={group.status} className="kitchen-column">
            <header className="kitchen-column-header">
              <h2>{orderStatusLabels[group.status]}</h2>
              <StatusPill tone={group.orders.length ? 'info' : 'muted'}>{group.orders.length}</StatusPill>
            </header>
            <div className="kitchen-stack">
              {group.orders.map((order) => (
                <article key={order.id} className="kitchen-ticket">
                  <header>
                    <div className="ticket-number">
                      <strong>{order.orderNumber}</strong>
                      <span className="muted">{order.customerName ?? order.origin}</span>
                    </div>
                    <StatusBadge status={order.status} />
                  </header>
                  <ul>
                    {order.items.map((item) => (
                      <li key={item.id}>
                        <span className="item-quantity">{item.quantity}x</span>
                        <span>{item.productName}</span>
                      </li>
                    ))}
                  </ul>
                  {order.notes && <span className="muted">{order.notes}</span>}
                  <footer>
                    {order.status === 'Accepted' && (
                      <button className="primary-button" type="button" onClick={() => start(order)} disabled={busyOrderId === order.id}>
                        <ChefHat size={18} />
                        Iniciar preparo
                      </button>
                    )}
                    {order.status === 'InPreparation' && (
                      <button className="primary-button" type="button" onClick={() => ready(order)} disabled={busyOrderId === order.id}>
                        <CheckCircle2 size={18} />
                        Marcar pronto
                      </button>
                    )}
                  </footer>
                </article>
              ))}
            </div>
          </div>
        ))}
      </section>
    </Page>
  )
}

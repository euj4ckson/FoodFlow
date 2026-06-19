import { Eye, Play, Plus } from 'lucide-react'
import { useCallback, useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { Alert, EmptyState, LoadingState, Page, StatusBadge } from '../components/ui'
import { orderService } from '../services/orderService'
import type { OrderResponse } from '../types'
import { dateTime, money } from '../utils/format'
import { nextStatus, orderStatusLabels } from '../utils/orders'

export function OrdersPage() {
  const [orders, setOrders] = useState<OrderResponse[]>([])
  const [loading, setLoading] = useState(true)
  const [busyOrderId, setBusyOrderId] = useState<string | null>(null)
  const [feedback, setFeedback] = useState('')
  const [error, setError] = useState('')
  const navigate = useNavigate()

  const load = useCallback(async () => {
    setError('')
    setLoading(true)
    try {
      setOrders(await orderService.list())
    } catch {
      setError('Nao foi possivel carregar os pedidos.')
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    load()
  }, [load])

  async function advance(order: OrderResponse) {
    const next = nextStatus(order.status)
    if (!next) return
    setBusyOrderId(order.id)
    setFeedback('')
    setError('')
    try {
      await orderService.updateStatus(order.id, next, null)
      setFeedback(`Pedido ${order.orderNumber} movido para ${orderStatusLabels[next]}.`)
      await load()
    } catch {
      setError('Nao foi possivel avancar o status do pedido.')
    } finally {
      setBusyOrderId(null)
    }
  }

  return (
    <Page
      title="Pedidos"
      description="Acompanhe pedidos em aberto, valores e proximos passos da operacao."
      action={
        <button className="primary-button" type="button" onClick={() => navigate('/orders/new')}>
          <Plus size={18} />
          Novo
        </button>
      }
    >
      {feedback && <Alert tone="success">{feedback}</Alert>}
      {error && <Alert tone="error">{error}</Alert>}
      {loading && <LoadingState label="Carregando pedidos..." />}
      {!loading && !orders.length && (
        <EmptyState
          title="Nenhum pedido encontrado"
          message="Crie um pedido de balcao ou sincronize o marketplace para acompanhar a fila por aqui."
          action={
            <button className="primary-button" type="button" onClick={() => navigate('/orders/new')}>
              <Plus size={18} />
              Novo pedido
            </button>
          }
        />
      )}
      <div className="order-list">
        {orders.map((order) => (
          <article key={order.id} className="order-card">
            <div className="order-card-title">
              <strong>{order.orderNumber}</strong>
              <span>{order.customerName ?? order.origin}</span>
              <span>{dateTime(order.createdAt)}</span>
            </div>
            <StatusBadge status={order.status} />
            <div className="order-card-meta">
              <span>Total</span>
              <strong>{money(order.total)}</strong>
            </div>
            <div className="row-actions">
              <button className="icon-button" type="button" onClick={() => navigate(`/orders/${order.id}`)} title="Detalhes">
                <Eye size={18} />
              </button>
              {nextStatus(order.status) && (
                <button className="icon-button" type="button" onClick={() => advance(order)} disabled={busyOrderId === order.id} title="Avancar status">
                  <Play size={18} />
                </button>
              )}
            </div>
          </article>
        ))}
      </div>
    </Page>
  )
}

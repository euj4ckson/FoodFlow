import { CreditCard } from 'lucide-react'
import { type FormEvent, useCallback, useEffect, useState } from 'react'
import { useParams } from 'react-router-dom'
import { Alert, DataTable, EmptyState, LoadingState, Page, Panel, StatusBadge } from '../components/ui'
import { orderService } from '../services/orderService'
import type { OrderResponse, PaymentMethod } from '../types'
import { money } from '../utils/format'

const paymentMethods: PaymentMethod[] = ['Cash', 'Pix', 'CreditCard', 'DebitCard', 'MealVoucher', 'Online', 'Marketplace']

export function OrderDetailPage() {
  const { id } = useParams()
  const [order, setOrder] = useState<OrderResponse | null>(null)
  const [payment, setPayment] = useState({ method: 'Pix' as PaymentMethod, amount: '' })
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [feedback, setFeedback] = useState('')
  const [error, setError] = useState('')

  const load = useCallback(async () => {
    if (!id) return
    setError('')
    setLoading(true)
    try {
      const currentOrder = await orderService.get(id)
      setOrder(currentOrder)
      setPayment((current) => ({ ...current, amount: String(currentOrder.total) }))
    } catch {
      setError('Nao foi possivel carregar o pedido.')
    } finally {
      setLoading(false)
    }
  }, [id])

  useEffect(() => {
    load()
  }, [load])

  async function addPayment(event: FormEvent) {
    event.preventDefault()
    if (!order) return
    setSaving(true)
    setFeedback('')
    setError('')
    try {
      await orderService.addPayment(order.id, { method: payment.method, amount: Number(payment.amount) })
      setFeedback('Pagamento registrado com sucesso.')
      await load()
    } catch {
      setError('Nao foi possivel registrar o pagamento.')
    } finally {
      setSaving(false)
    }
  }

  if (loading && !order) {
    return (
      <Page title="Pedido">
        <LoadingState label="Carregando pedido..." />
      </Page>
    )
  }

  return (
    <Page title={order ? `Pedido ${order.orderNumber}` : 'Pedido'} description="Resumo financeiro, itens e pagamentos do pedido.">
      {feedback && <Alert tone="success">{feedback}</Alert>}
      {error && <Alert tone="error">{error}</Alert>}
      {!order && <EmptyState title="Pedido nao encontrado" message="Verifique se o pedido ainda existe ou volte para a lista de pedidos." />}
      {order && (
        <>
          <section className="detail-grid">
            <Panel title="Resumo">
              <dl className="details">
                <div>
                  <dt>Status</dt>
                  <dd>
                    <StatusBadge status={order.status} />
                  </dd>
                </div>
                <div>
                  <dt>Pagamento</dt>
                  <dd>{order.paymentStatus === 'Paid' ? 'Pago' : 'Pendente'}</dd>
                </div>
                <div>
                  <dt>Total</dt>
                  <dd>{money(order.total)}</dd>
                </div>
              </dl>
            </Panel>
            <Panel title="Pagamento">
              <form className="inline-form payment-form" onSubmit={addPayment}>
                <select value={payment.method} onChange={(event) => setPayment({ ...payment, method: event.target.value as PaymentMethod })}>
                  {paymentMethods.map((method) => (
                    <option key={method} value={method}>
                      {method}
                    </option>
                  ))}
                </select>
                <input value={payment.amount} onChange={(event) => setPayment({ ...payment, amount: event.target.value })} type="number" min="0" step="0.01" />
                <button className="primary-button" type="submit" disabled={saving}>
                  <CreditCard size={18} />
                  Lancar
                </button>
              </form>
            </Panel>
          </section>
          <DataTable headers={['Item', 'Qtd', 'Unitario', 'Total']}>
            {order.items.map((item) => (
              <tr key={item.id}>
                <td data-label="Item">{item.productName}</td>
                <td data-label="Qtd">{item.quantity}</td>
                <td data-label="Unitario">{money(item.unitPrice)}</td>
                <td data-label="Total">{money(item.total)}</td>
              </tr>
            ))}
          </DataTable>
        </>
      )}
    </Page>
  )
}

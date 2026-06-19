import { CheckCircle2, Plus } from 'lucide-react'
import { type FormEvent, useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { Alert, EmptyState, LoadingState, Page, Panel } from '../components/ui'
import { productService } from '../services/catalogService'
import { orderService } from '../services/orderService'
import type { ProductResponse } from '../types'
import { money } from '../utils/format'

interface OrderLineState {
  productId: string
  quantity: number
}

export function CreateOrderPage() {
  const [products, setProducts] = useState<ProductResponse[]>([])
  const [lines, setLines] = useState<OrderLineState[]>([])
  const [deliveryFee, setDeliveryFee] = useState('0')
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')
  const navigate = useNavigate()

  useEffect(() => {
    productService
      .list()
      .then((data) => {
        const available = data.filter((product) => product.isAvailable)
        setProducts(available)
        setLines(available[0] ? [{ productId: available[0].id, quantity: 1 }] : [])
      })
      .catch(() => setError('Nao foi possivel carregar os produtos disponiveis.'))
      .finally(() => setLoading(false))
  }, [])

  async function submit(event: FormEvent) {
    event.preventDefault()
    setSaving(true)
    setError('')
    try {
      const order = await orderService.create({
        customerId: null,
        origin: 'Counter',
        discount: 0,
        deliveryFee: Number(deliveryFee),
        notes: '',
        items: lines.map((line) => ({ ...line, notes: '', additionals: [] })),
      })
      navigate(`/orders/${order.id}`)
    } catch {
      setError('Nao foi possivel criar o pedido.')
    } finally {
      setSaving(false)
    }
  }

  return (
    <Page title="Criacao de pedido" description="Monte um pedido rapido usando os produtos disponiveis do cardapio.">
      {error && <Alert tone="error">{error}</Alert>}
      {loading && <LoadingState label="Carregando produtos..." />}
      {!loading && !products.length && <EmptyState title="Nenhum produto disponivel" message="Ative produtos no cardapio antes de criar pedidos." />}
      {!!products.length && (
        <Panel title="Itens do pedido">
          <form className="order-form" onSubmit={submit}>
            {lines.map((line, index) => (
              <div className="line-editor" key={`${line.productId}-${index}`}>
                <label className="field">
                  Produto
                  <select
                    value={line.productId}
                    onChange={(event) =>
                      setLines((current) => current.map((item, itemIndex) => (itemIndex === index ? { ...item, productId: event.target.value } : item)))
                    }
                  >
                    {products.map((product) => (
                      <option key={product.id} value={product.id}>
                        {product.name} - {money(product.price)}
                      </option>
                    ))}
                  </select>
                </label>
                <label className="field">
                  Qtd
                  <input
                    value={line.quantity}
                    onChange={(event) =>
                      setLines((current) => current.map((item, itemIndex) => (itemIndex === index ? { ...item, quantity: Number(event.target.value) } : item)))
                    }
                    type="number"
                    min="1"
                  />
                </label>
              </div>
            ))}
            <div className="button-row">
              <button
                className="ghost-button"
                type="button"
                onClick={() => setLines((current) => [...current, { productId: products[0]?.id ?? '', quantity: 1 }])}
                disabled={!products.length}
              >
                <Plus size={18} />
                Item
              </button>
            </div>
            <label className="single-field">
              Taxa de entrega
              <input value={deliveryFee} onChange={(event) => setDeliveryFee(event.target.value)} type="number" min="0" step="0.01" />
            </label>
            <button className="primary-button" type="submit" disabled={!lines.length || saving}>
              <CheckCircle2 size={18} />
              Criar pedido
            </button>
          </form>
        </Panel>
      )}
    </Page>
  )
}

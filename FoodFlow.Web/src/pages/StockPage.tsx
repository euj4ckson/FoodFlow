import { Plus } from 'lucide-react'
import { type FormEvent, useCallback, useEffect, useState } from 'react'
import { Alert, DataTable, EmptyState, LoadingState, Page, Panel, StatusPill } from '../components/ui'
import { stockService } from '../services/stockService'
import type { StockItemResponse } from '../types'

export function StockPage() {
  const [items, setItems] = useState<StockItemResponse[]>([])
  const [lowStock, setLowStock] = useState<StockItemResponse[]>([])
  const [form, setForm] = useState({ name: '', unit: 'un', currentQuantity: '0', minimumQuantity: '0' })
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [feedback, setFeedback] = useState('')
  const [error, setError] = useState('')

  const load = useCallback(async () => {
    setError('')
    setLoading(true)
    try {
      const [itemsResult, lowResult] = await Promise.all([stockService.listItems(), stockService.lowStock()])
      setItems(itemsResult)
      setLowStock(lowResult)
    } catch {
      setError('Nao foi possivel carregar o estoque.')
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    load()
  }, [load])

  async function create(event: FormEvent) {
    event.preventDefault()
    setSaving(true)
    setFeedback('')
    setError('')
    try {
      await stockService.createItem({
        name: form.name,
        unit: form.unit,
        currentQuantity: Number(form.currentQuantity),
        minimumQuantity: Number(form.minimumQuantity),
        isActive: true,
      })
      setForm({ name: '', unit: 'un', currentQuantity: '0', minimumQuantity: '0' })
      setFeedback('Item de estoque cadastrado com sucesso.')
      await load()
    } catch {
      setError('Nao foi possivel cadastrar o item de estoque.')
    } finally {
      setSaving(false)
    }
  }

  return (
    <Page title="Estoque" description="Controle insumos, niveis minimos e alertas de reposicao.">
      {feedback && <Alert tone="success">{feedback}</Alert>}
      {error && <Alert tone="error">{error}</Alert>}
      <section className="inventory-grid">
        <Panel title="Novo item" description="Cadastre ingredientes e materiais usados na producao.">
          <form className="stack-form" onSubmit={create}>
            <label className="field">
              Item
              <input value={form.name} onChange={(event) => setForm({ ...form, name: event.target.value })} placeholder="Queijo mussarela" required />
            </label>
            <label className="field">
              Unidade
              <input value={form.unit} onChange={(event) => setForm({ ...form, unit: event.target.value })} placeholder="kg" required />
            </label>
            <label className="field">
              Quantidade atual
              <input value={form.currentQuantity} onChange={(event) => setForm({ ...form, currentQuantity: event.target.value })} type="number" min="0" step="0.001" />
            </label>
            <label className="field">
              Quantidade minima
              <input value={form.minimumQuantity} onChange={(event) => setForm({ ...form, minimumQuantity: event.target.value })} type="number" min="0" step="0.001" />
            </label>
            <button className="primary-button" type="submit" disabled={saving}>
              <Plus size={18} />
              Adicionar
            </button>
          </form>
        </Panel>
        <Panel title="Estoque baixo" description="Itens abaixo ou iguais ao minimo configurado.">
          {!lowStock.length && <EmptyState title="Sem alertas" message="Nenhum item esta abaixo do minimo neste momento." />}
          {!!lowStock.length && (
            <div className="chip-list">
              {lowStock.map((item) => (
                <StatusPill key={item.id} tone="danger">
                  {item.name}: {item.currentQuantity} {item.unit}
                </StatusPill>
              ))}
            </div>
          )}
        </Panel>
      </section>
      {loading && <LoadingState label="Carregando estoque..." />}
      {!loading && !items.length && <EmptyState title="Nenhum item cadastrado" message="Cadastre insumos para acompanhar saldo e alertas de reposicao." />}
      {!!items.length && (
        <DataTable headers={['Item', 'Unidade', 'Atual', 'Minimo', 'Status']}>
          {items.map((item) => (
            <tr key={item.id}>
              <td data-label="Item">{item.name}</td>
              <td data-label="Unidade">{item.unit}</td>
              <td data-label="Atual">{item.currentQuantity}</td>
              <td data-label="Minimo">{item.minimumQuantity}</td>
              <td data-label="Status">
                <StatusPill tone={item.currentQuantity <= item.minimumQuantity ? 'danger' : 'ok'}>
                  {item.currentQuantity <= item.minimumQuantity ? 'Baixo' : 'Ok'}
                </StatusPill>
              </td>
            </tr>
          ))}
        </DataTable>
      )}
    </Page>
  )
}

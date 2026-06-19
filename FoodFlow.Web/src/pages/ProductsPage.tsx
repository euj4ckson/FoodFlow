import { CheckCircle2, Plus, Trash2, XCircle } from 'lucide-react'
import { type FormEvent, useCallback, useEffect, useState } from 'react'
import { Alert, DataTable, EmptyState, LoadingState, Page, Panel, StatusPill } from '../components/ui'
import { categoryService, productService } from '../services/catalogService'
import type { CategoryResponse, ProductResponse } from '../types'
import { money } from '../utils/format'

interface ProductFormState {
  name: string
  price: string
  categoryId: string
  preparationTimeInMinutes: string
}

export function ProductsPage() {
  const [products, setProducts] = useState<ProductResponse[]>([])
  const [categories, setCategories] = useState<CategoryResponse[]>([])
  const [form, setForm] = useState<ProductFormState>({ name: '', price: '0', categoryId: '', preparationTimeInMinutes: '10' })
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [feedback, setFeedback] = useState('')
  const [error, setError] = useState('')

  const load = useCallback(async () => {
    setError('')
    setLoading(true)
    try {
      const [productsResult, categoriesResult] = await Promise.all([productService.list(), categoryService.list()])
      setProducts(productsResult)
      setCategories(categoriesResult)
      setForm((current) => ({ ...current, categoryId: current.categoryId || categoriesResult[0]?.id || '' }))
    } catch {
      setError('Nao foi possivel carregar produtos e categorias.')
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
      await productService.create({
        categoryId: form.categoryId,
        name: form.name,
        description: '',
        price: Number(form.price),
        preparationTimeInMinutes: Number(form.preparationTimeInMinutes),
        isAvailable: true,
        imageUrl: '',
      })
      setForm((current) => ({ ...current, name: '', price: '0' }))
      setFeedback('Produto cadastrado com sucesso.')
      await load()
    } catch {
      setError('Nao foi possivel cadastrar o produto.')
    } finally {
      setSaving(false)
    }
  }

  async function toggle(product: ProductResponse) {
    setFeedback('')
    setError('')
    try {
      await productService.setAvailability(product.id, !product.isAvailable)
      setFeedback('Disponibilidade atualizada.')
      await load()
    } catch {
      setError('Nao foi possivel alterar a disponibilidade.')
    }
  }

  async function remove(product: ProductResponse) {
    const confirmed = window.confirm(`Excluir o produto "${product.name}"?`)
    if (!confirmed) return
    setFeedback('')
    setError('')
    try {
      await productService.delete(product.id)
      setFeedback('Produto excluido com sucesso.')
      await load()
    } catch {
      setError('Nao foi possivel excluir o produto.')
    }
  }

  return (
    <Page title="Produtos" description="Gerencie cardapio, preco, tempo de preparo e disponibilidade de venda.">
      {feedback && <Alert tone="success">{feedback}</Alert>}
      {error && <Alert tone="error">{error}</Alert>}
      <Panel title="Novo produto" description="Cadastre itens prontos para venda no balcao, delivery ou marketplace.">
        <form className="inline-form product-form" onSubmit={create}>
          <label className="field">
            Produto
            <input value={form.name} onChange={(event) => setForm({ ...form, name: event.target.value })} placeholder="X-Burger" required />
          </label>
          <label className="field">
            Preco
            <input value={form.price} onChange={(event) => setForm({ ...form, price: event.target.value })} type="number" min="0" step="0.01" />
          </label>
          <label className="field">
            Preparo
            <input
              value={form.preparationTimeInMinutes}
              onChange={(event) => setForm({ ...form, preparationTimeInMinutes: event.target.value })}
              type="number"
              min="0"
            />
          </label>
          <label className="field">
            Categoria
            <select value={form.categoryId} onChange={(event) => setForm({ ...form, categoryId: event.target.value })} required>
              {categories.map((category) => (
                <option key={category.id} value={category.id}>
                  {category.name}
                </option>
              ))}
            </select>
          </label>
          <button className="primary-button" type="submit" disabled={saving || !categories.length}>
            <Plus size={18} />
            Adicionar
          </button>
        </form>
      </Panel>
      {loading && <LoadingState label="Carregando produtos..." />}
      {!loading && !products.length && <EmptyState title="Nenhum produto cadastrado" message="Cadastre o primeiro item para montar o cardapio da empresa." />}
      {!!products.length && (
        <DataTable headers={['Produto', 'Categoria', 'Preco', 'Preparo', 'Status', 'Acoes']}>
          {products.map((product) => (
            <tr key={product.id}>
              <td data-label="Produto">{product.name}</td>
              <td data-label="Categoria">{product.categoryName}</td>
              <td data-label="Preco">{money(product.price)}</td>
              <td data-label="Preparo">{product.preparationTimeInMinutes} min</td>
              <td data-label="Status">
                <StatusPill tone={product.isAvailable ? 'ok' : 'danger'}>{product.isAvailable ? 'Disponivel' : 'Indisponivel'}</StatusPill>
              </td>
              <td data-label="Acoes">
                <div className="table-actions">
                  <button className="icon-button" type="button" onClick={() => toggle(product)} title="Alternar disponibilidade">
                    {product.isAvailable ? <XCircle size={18} /> : <CheckCircle2 size={18} />}
                  </button>
                  <button className="icon-button danger" type="button" onClick={() => remove(product)} title="Excluir produto">
                    <Trash2 size={18} />
                  </button>
                </div>
              </td>
            </tr>
          ))}
        </DataTable>
      )}
    </Page>
  )
}

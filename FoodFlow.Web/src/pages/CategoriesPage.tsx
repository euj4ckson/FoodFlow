import { Plus, Trash2 } from 'lucide-react'
import { type FormEvent, useCallback, useEffect, useState } from 'react'
import { Alert, DataTable, EmptyState, LoadingState, Page, Panel, StatusPill } from '../components/ui'
import { categoryService } from '../services/catalogService'
import type { CategoryResponse } from '../types'

export function CategoriesPage() {
  const [categories, setCategories] = useState<CategoryResponse[]>([])
  const [name, setName] = useState('')
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [feedback, setFeedback] = useState('')
  const [error, setError] = useState('')

  const load = useCallback(async () => {
    setError('')
    setLoading(true)
    try {
      setCategories(await categoryService.list())
    } catch {
      setError('Nao foi possivel carregar as categorias.')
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
      await categoryService.create({ name, description: '', isActive: true, displayOrder: categories.length + 1 })
      setName('')
      setFeedback('Categoria cadastrada com sucesso.')
      await load()
    } catch {
      setError('Nao foi possivel cadastrar a categoria.')
    } finally {
      setSaving(false)
    }
  }

  async function remove(category: CategoryResponse) {
    const confirmed = window.confirm(`Excluir a categoria "${category.name}"?`)
    if (!confirmed) return
    setFeedback('')
    setError('')
    try {
      await categoryService.delete(category.id)
      setFeedback('Categoria excluida com sucesso.')
      await load()
    } catch {
      setError('Nao foi possivel excluir a categoria.')
    }
  }

  return (
    <Page title="Categorias" description="Organize o cardapio em grupos claros para venda e producao.">
      {feedback && <Alert tone="success">{feedback}</Alert>}
      {error && <Alert tone="error">{error}</Alert>}
      <Panel title="Nova categoria">
        <form className="inline-form" onSubmit={create}>
          <label className="field">
            Nome
            <input value={name} onChange={(event) => setName(event.target.value)} placeholder="Hamburgueres" required />
          </label>
          <button className="primary-button" type="submit" disabled={saving}>
            <Plus size={18} />
            Adicionar
          </button>
        </form>
      </Panel>
      {loading && <LoadingState label="Carregando categorias..." />}
      {!loading && !categories.length && <EmptyState title="Nenhuma categoria cadastrada" message="Crie categorias para agrupar produtos no cardapio." />}
      {!!categories.length && (
        <DataTable headers={['Nome', 'Ordem', 'Status', 'Acoes']}>
          {categories.map((category) => (
            <tr key={category.id}>
              <td data-label="Nome">{category.name}</td>
              <td data-label="Ordem">{category.displayOrder}</td>
              <td data-label="Status">
                <StatusPill tone={category.isActive ? 'ok' : 'muted'}>{category.isActive ? 'Ativa' : 'Inativa'}</StatusPill>
              </td>
              <td data-label="Acoes">
                <div className="table-actions">
                  <button className="icon-button danger" type="button" onClick={() => remove(category)} title="Excluir categoria">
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

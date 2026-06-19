import { Plus, RefreshCw } from 'lucide-react'
import { useCallback, useEffect, useState } from 'react'
import { Alert, DataTable, EmptyState, LoadingState, Page } from '../components/ui'
import { integrationService } from '../services/integrationService'
import type { IntegrationLogResponse } from '../types'
import { dateTime } from '../utils/format'

export function IntegrationsPage() {
  const [logs, setLogs] = useState<IntegrationLogResponse[]>([])
  const [syncing, setSyncing] = useState(false)
  const [loading, setLoading] = useState(true)
  const [feedback, setFeedback] = useState('')
  const [error, setError] = useState('')

  const load = useCallback(async () => {
    setError('')
    setLoading(true)
    try {
      setLogs(await integrationService.logs())
    } catch {
      setError('Nao foi possivel carregar os logs de integracao.')
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    load()
  }, [load])

  async function generate() {
    setSyncing(true)
    setFeedback('')
    setError('')
    try {
      await integrationService.generateFakeOrder()
      setFeedback('Pedido fake gerado. Execute a sincronizacao para importar o pedido.')
    } catch {
      setError('Nao foi possivel gerar o pedido fake.')
    } finally {
      setSyncing(false)
    }
  }

  async function sync() {
    setSyncing(true)
    setFeedback('')
    setError('')
    try {
      await integrationService.syncMarketplace()
      setFeedback('Sincronizacao concluida.')
      await load()
    } catch {
      setError('Nao foi possivel sincronizar o marketplace fake.')
    } finally {
      setSyncing(false)
    }
  }

  return (
    <Page title="Integracoes" description="Simule eventos de marketplace e acompanhe a trilha de sincronizacao.">
      {feedback && <Alert tone="success">{feedback}</Alert>}
      {error && <Alert tone="error">{error}</Alert>}
      <section className="integration-actions-grid">
        <article className="integration-action">
          <div>
            <h2>Pedido fake</h2>
            <p>Gera um evento externo para testar o fluxo marketplace sem integracao real.</p>
          </div>
          <button className="primary-button" type="button" onClick={generate} disabled={syncing}>
            <Plus size={18} />
            Gerar pedido
          </button>
        </article>
        <article className="integration-action">
          <div>
            <h2>Sincronizacao</h2>
            <p>Busca eventos pendentes, converte para pedido interno e registra logs.</p>
          </div>
          <button className="ghost-button" type="button" onClick={sync} disabled={syncing}>
            <RefreshCw size={18} />
            Sincronizar
          </button>
        </article>
      </section>
      {loading && <LoadingState label="Carregando logs..." />}
      {!loading && !logs.length && <EmptyState title="Sem logs de integracao" message="Gere e sincronize um pedido fake para preencher o historico." />}
      {!!logs.length && (
        <DataTable headers={['Data', 'Nivel', 'Mensagem', 'Detalhes']}>
          {logs.map((log) => (
            <tr key={log.id}>
              <td data-label="Data">{dateTime(log.createdAt)}</td>
              <td data-label="Nivel">{log.level}</td>
              <td data-label="Mensagem">{log.message}</td>
              <td data-label="Detalhes">{log.details}</td>
            </tr>
          ))}
        </DataTable>
      )}
    </Page>
  )
}

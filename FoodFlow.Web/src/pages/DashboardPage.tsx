import { AlertTriangle, ClipboardList, DollarSign, PackageSearch, ReceiptText } from 'lucide-react'
import { useCallback, useEffect, useState } from 'react'
import { Alert, EmptyState, LoadingState, Metric, Page, Panel, RefreshButton } from '../components/ui'
import { dashboardService } from '../services/dashboardService'
import type { DashboardSummaryResponse, SalesByPeriodResponse, TopProductResponse } from '../types'
import { money, shortDate } from '../utils/format'

export function DashboardPage() {
  const [summary, setSummary] = useState<DashboardSummaryResponse | null>(null)
  const [sales, setSales] = useState<SalesByPeriodResponse[]>([])
  const [topProducts, setTopProducts] = useState<TopProductResponse[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  const load = useCallback(async () => {
    setError('')
    setLoading(true)
    try {
      const [summaryResult, salesResult, topResult] = await Promise.all([
        dashboardService.summary(),
        dashboardService.salesByPeriod(),
        dashboardService.topProducts(),
      ])
      setSummary(summaryResult)
      setSales(salesResult)
      setTopProducts(topResult)
    } catch {
      setError('Nao foi possivel carregar o dashboard.')
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    load()
  }, [load])

  const maxSales = Math.max(1, ...sales.map((item) => item.total))

  return (
    <Page
      title="Dashboard"
      description="Visao rapida da operacao, vendas e pontos que precisam de atencao."
      action={<RefreshButton onClick={load} disabled={loading} />}
    >
      {error && <Alert tone="error">{error}</Alert>}
      <section className="metric-grid">
        <Metric label="Faturamento hoje" value={money(summary?.revenueToday ?? 0)} icon={<DollarSign size={19} />} />
        <Metric label="Pedidos hoje" value={String(summary?.ordersToday ?? 0)} icon={<ClipboardList size={19} />} />
        <Metric label="Pedidos abertos" value={String(summary?.openOrders ?? 0)} icon={<ReceiptText size={19} />} />
        <Metric label="Estoque baixo" value={String(summary?.lowStockItems ?? 0)} icon={<AlertTriangle size={19} />} />
        <Metric label="Ticket medio" value={money(summary?.averageTicket ?? 0)} icon={<PackageSearch size={19} />} />
      </section>
      {loading && <LoadingState label="Atualizando indicadores..." />}
      <section className="split-grid">
        <Panel title="Vendas por periodo" description="Comparativo dos ultimos dias com base nos pedidos pagos.">
          <div className="mini-chart">
            {!loading && !sales.length && <EmptyState title="Sem vendas no periodo" message="As vendas aparecerao aqui quando houver pedidos pagos." />}
            {sales.map((item) => {
              const width = Math.max(6, Math.round((item.total / maxSales) * 100))
              return (
                <div key={item.date} className="bar-row">
                  <span>{shortDate(item.date)}</span>
                  <div>
                    <i style={{ width: `${width}%` }} />
                  </div>
                  <strong>{money(item.total)}</strong>
                </div>
              )
            })}
          </div>
        </Panel>
        <Panel title="Produtos mais vendidos" description="Itens com maior saida no periodo consolidado.">
          {!loading && !topProducts.length && <EmptyState title="Sem produtos vendidos" message="O ranking sera preenchido conforme os pedidos forem lancados." />}
          <div className="rank-list">
            {topProducts.map((product, index) => (
              <div key={product.productId} className="rank-row">
                <span className="rank-index">{index + 1}</span>
                <div>
                  <strong>{product.productName}</strong>
                  <span>{product.quantity} unidades</span>
                </div>
                <strong>{money(product.total)}</strong>
              </div>
            ))}
          </div>
        </Panel>
      </section>
    </Page>
  )
}

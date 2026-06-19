import { Inbox, RefreshCw } from 'lucide-react'
import type { ReactNode } from 'react'
import type { OrderStatus } from '../types'
import { orderStatusLabels } from '../utils/orders'

export type PillTone = 'ok' | 'danger' | 'warn' | 'info' | 'muted'
export type AlertTone = 'success' | 'error' | 'info'

export function Page({
  title,
  description,
  action,
  children,
}: {
  title: string
  description?: string
  action?: ReactNode
  children: ReactNode
}) {
  return (
    <section className="page">
      <header className="page-header">
        <div className="page-title">
          <h1>{title}</h1>
          {description && <p>{description}</p>}
        </div>
        {action}
      </header>
      {children}
    </section>
  )
}

export function Panel({
  title,
  description,
  action,
  children,
}: {
  title: string
  description?: string
  action?: ReactNode
  children: ReactNode
}) {
  return (
    <section className="panel">
      <header className="panel-header">
        <div>
          <h2>{title}</h2>
          {description && <p>{description}</p>}
        </div>
        {action}
      </header>
      {children}
    </section>
  )
}

export function Metric({ label, value, helper, icon }: { label: string; value: string; helper?: string; icon?: ReactNode }) {
  return (
    <article className="metric">
      {icon && <div className="metric-icon">{icon}</div>}
      <div>
        <span>{label}</span>
        <strong>{value}</strong>
        {helper && <small>{helper}</small>}
      </div>
    </article>
  )
}

export function DataTable({ headers, children, className = '' }: { headers: string[]; children: ReactNode; className?: string }) {
  return (
    <div className={`table-wrap responsive-table ${className}`.trim()}>
      <table>
        <thead>
          <tr>
            {headers.map((header) => (
              <th key={header}>{header}</th>
            ))}
          </tr>
        </thead>
        <tbody>{children}</tbody>
      </table>
    </div>
  )
}

export function StatusBadge({ status }: { status: OrderStatus }) {
  const tone: PillTone = status === 'Cancelled' ? 'danger' : status === 'Delivered' ? 'ok' : status === 'Ready' ? 'warn' : 'info'
  return <StatusPill tone={tone}>{orderStatusLabels[status]}</StatusPill>
}

export function StatusPill({ tone, children }: { tone: PillTone; children: ReactNode }) {
  return <span className={`pill ${tone}`}>{children}</span>
}

export function RefreshButton({ onClick, disabled = false }: { onClick: () => void; disabled?: boolean }) {
  return (
    <button className="icon-button" type="button" onClick={onClick} disabled={disabled} title="Atualizar">
      <RefreshCw size={18} />
    </button>
  )
}

export function Alert({ tone, children }: { tone: AlertTone; children: ReactNode }) {
  return <p className={`alert ${tone}`}>{children}</p>
}

export function LoadingState({ label = 'Carregando dados...' }: { label?: string }) {
  return (
    <div className="loading-state">
      <div className="loading-state-content">
        <span className="spinner" />
        <p>{label}</p>
      </div>
    </div>
  )
}

export function EmptyState({ title, message, action }: { title: string; message: string; action?: ReactNode }) {
  return (
    <div className="empty-state">
      <div className="empty-state-content">
        <Inbox size={32} />
        <h2>{title}</h2>
        <p>{message}</p>
        {action}
      </div>
    </div>
  )
}

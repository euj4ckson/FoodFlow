import type { OrderStatus } from '../types'

export const orderStatusLabels: Record<OrderStatus, string> = {
  Received: 'Recebido',
  Accepted: 'Aceito',
  InPreparation: 'Em preparo',
  Ready: 'Pronto',
  OutForDelivery: 'Saiu para entrega',
  Delivered: 'Entregue',
  Cancelled: 'Cancelado',
}

export function nextStatus(status: OrderStatus): OrderStatus | null {
  const transitions: Partial<Record<OrderStatus, OrderStatus>> = {
    Received: 'Accepted',
    Accepted: 'InPreparation',
    InPreparation: 'Ready',
    Ready: 'OutForDelivery',
    OutForDelivery: 'Delivered',
  }

  return transitions[status] ?? null
}

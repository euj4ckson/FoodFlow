import { api } from '../api/client'
import type { AddPaymentRequest, CreateOrderRequest, OrderResponse, OrderStatus } from '../types'

export const orderService = {
  list() {
    return api.get<OrderResponse[]>('/api/orders').then((response) => response.data)
  },
  get(id: string) {
    return api.get<OrderResponse>(`/api/orders/${id}`).then((response) => response.data)
  },
  create(request: CreateOrderRequest) {
    return api.post<OrderResponse>('/api/orders', request).then((response) => response.data)
  },
  updateStatus(id: string, status: OrderStatus, notes?: string | null) {
    return api.patch<OrderResponse>(`/api/orders/${id}/status`, { status, notes }).then((response) => response.data)
  },
  addPayment(id: string, request: AddPaymentRequest) {
    return api.post<OrderResponse>(`/api/orders/${id}/payments`, request).then((response) => response.data)
  },
}

export const kitchenService = {
  listOrders() {
    return api.get<OrderResponse[]>('/api/kitchen/orders').then((response) => response.data)
  },
  startPreparation(id: string) {
    return api.patch<OrderResponse>(`/api/kitchen/orders/${id}/start-preparation`).then((response) => response.data)
  },
  markReady(id: string) {
    return api.patch<OrderResponse>(`/api/kitchen/orders/${id}/mark-ready`).then((response) => response.data)
  },
}

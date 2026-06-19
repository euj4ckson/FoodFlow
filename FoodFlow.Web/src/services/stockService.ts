import { api } from '../api/client'
import type { StockItemRequest, StockItemResponse } from '../types'

export const stockService = {
  listItems() {
    return api.get<StockItemResponse[]>('/api/stock/items').then((response) => response.data)
  },
  lowStock() {
    return api.get<StockItemResponse[]>('/api/stock/low-stock').then((response) => response.data)
  },
  createItem(request: StockItemRequest) {
    return api.post<StockItemResponse>('/api/stock/items', request).then((response) => response.data)
  },
}
